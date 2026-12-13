
using IndustrialFastenerVisionSystem.Models;
using IndustrialFastenerVisionSystem.Models.Defects;
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Algorithms
{
    /// <summary>
    /// 螺杆表面特征分析器。
    /// 负责螺杆区域提取、逐行特征分析、划痕检测及脏污检测。
    /// </summary>
    public class ShaftFeatureAnalyzer
    {
        // ==================== 螺杆区域提取 ====================

        /// <summary>
        /// 从原始图像中提取螺杆区域。
        /// </summary>
        /// <param name="sourceImage">原始图像。</param>
        /// <param name="dimensions">工件尺寸数据。</param>
        /// <param name="mask">工件掩膜。</param>
        /// <returns>螺杆图像区域，提取失败时返回 null。</returns>
        public Mat? ExtractShaftRegion(
            Mat sourceImage,
            DimensionResult dimensions,
            Mat mask)
        {
            if (sourceImage == null || sourceImage.Empty())
                return null;

            if (mask == null || mask.Empty())
                return null;

            if (sourceImage.Size() != mask.Size())
                return null;

            Rect? rect = GetShaftRect(mask, dimensions);

            if (rect == null)
                return null;

            return new Mat(sourceImage, rect.Value).Clone();
        }

        /// <summary>
        /// 从工件掩膜中提取螺杆区域。
        /// </summary>
        /// <param name="mask">工件掩膜。</param>
        /// <param name="dimensions">工件尺寸数据。</param>
        /// <returns>螺杆掩膜区域，提取失败时返回 null。</returns>
        public Mat? ExtractShaftMask(
            Mat mask,
            DimensionResult dimensions)
        {
            if (mask == null || mask.Empty())
                return null;

            Rect? rect = GetShaftRect(mask, dimensions);

            if (rect == null)
                return null;

            return new Mat(mask, rect.Value).Clone();
        }


        // ==================== 螺杆逐行特征分析 ====================

        /// <summary>
        /// 计算螺杆区域逐行灰度与纹理特征。
        /// 包括平均灰度、灰度标准差和平均梯度。
        /// </summary>
        /// <param name="shaftRegion">螺杆图像区域。</param>
        /// <param name="shaftMask">螺杆区域掩膜。</param>
        /// <param name="originalStartY">螺杆 ROI 在原图中的起始 Y 坐标。</param>
        /// <returns>逐行特征数据列表。</returns>
        public List<ShaftRowFeature> AnalyzeRows(
            Mat shaftRegion,
            Mat shaftMask,
            int originalStartY)
        {
            var features = new List<ShaftRowFeature>();


            // ==================== 1. 输入检查 ====================

            if (shaftRegion == null || shaftRegion.Empty())
                return features;

            if (shaftMask == null || shaftMask.Empty())
                return features;

            if (shaftRegion.Size() != shaftMask.Size())
                return features;


            // ==================== 2. 转换为灰度图 ====================

            using Mat gray = new Mat();

            if (shaftRegion.Channels() == 1)
                shaftRegion.CopyTo(gray);
            else
                Cv2.CvtColor(
                    shaftRegion,
                    gray,
                    ColorConversionCodes.BGR2GRAY);


            // ==================== 3. 计算图像梯度 ====================

            using Mat gradX = new Mat();
            using Mat gradY = new Mat();
            using Mat gradient = new Mat();

            Cv2.Sobel(gray, gradX, MatType.CV_32F, 1, 0, 3);
            Cv2.Sobel(gray, gradY, MatType.CV_32F, 0, 1, 3);

            Cv2.Magnitude(gradX, gradY, gradient);


            // ==================== 4. 逐行统计特征 ====================

            for (int y = 0; y < gray.Rows; y++)
            {
                double sum = 0;
                double sumSquared = 0;
                double gradientSum = 0;

                int pixelCount = 0;

                for (int x = 0; x < gray.Cols; x++)
                {
                    // 只统计掩膜内部的有效像素
                    if (shaftMask.At<byte>(y, x) == 0)
                        continue;

                    double pixel = gray.At<byte>(y, x);
                    double grad = gradient.At<float>(y, x);

                    sum += pixel;
                    sumSquared += pixel * pixel;
                    gradientSum += grad;

                    pixelCount++;
                }


                // ==================== 5. 有效像素数量检查 ====================

                if (pixelCount < 15)
                    continue;


                // ==================== 6. 计算灰度与纹理特征 ====================

                // 平均灰度
                double mean = sum / pixelCount;

                // 灰度标准差
                double variance =
                    sumSquared / pixelCount - mean * mean;

                double stdDev = Math.Sqrt(Math.Max(0, variance));

                // 平均梯度
                double meanGradient = gradientSum / pixelCount;


                // ==================== 7. 保存逐行特征 ====================

                features.Add(new ShaftRowFeature
                {
                    Y = originalStartY + y,
                    Mean = mean,
                    StdDev = stdDev,
                    Gradient = meanGradient,
                    PixelCount = pixelCount
                });
            }

            return features;
        }


        // ==================== 螺杆划痕检测 ====================

        /// <summary>
        /// 利用灰度和梯度曲线的动态阈值，寻找异常突变区域。
        /// 通过连续正常行间隔处理合并相邻异常区域。
        /// </summary>
        /// <param name="features">螺杆逐行特征数据。</param>
        /// <param name="sensitivity">异常检测灵敏度，默认值为 2.2。</param>
        /// <returns>异常区域的原图 Y 坐标范围。</returns>
        public List<(int StartY, int EndY)> FindAnomaliesEnhanced(
            List<ShaftRowFeature> features,
            double sensitivity = 2.2)
        {
            var anomalies = new List<(int StartY, int EndY)>();

            if (features == null || features.Count < 20)
                return anomalies;


            // ==================== 1. 提取特征曲线 ====================

            var meanCurve = features.Select(f => f.Mean).ToArray();
            var gradCurve = features.Select(f => f.Gradient).ToArray();


            // ==================== 2. 计算全局均值和标准差 ====================

            double meanAvg = meanCurve.Average();

            double meanStd = Math.Sqrt(
                meanCurve.Sum(v => (v - meanAvg) * (v - meanAvg)) /
                meanCurve.Length);

            double gradAvg = gradCurve.Average();

            double gradStd = Math.Sqrt(
                gradCurve.Sum(v => (v - gradAvg) * (v - gradAvg)) /
                gradCurve.Length);


            // ==================== 3. 计算动态异常阈值 ====================

            double meanUpper = meanAvg + sensitivity * meanStd;
            double gradUpper = gradAvg + sensitivity * gradStd;


            // ==================== 4. 初始化异常区域状态 ====================

            bool inAnomaly = false;
            int startY = 0;

            // 记录异常区域中连续正常行的数量
            int normalGapCount = 0;

            // 允许异常区域中间出现的最大正常行数
            int maxNormalGap = 2;


            // ==================== 5. 遍历并识别异常区域 ====================

            for (int i = 1; i < features.Count - 1; i++)
            {
                // 当前行灰度或梯度超过动态阈值
                bool isPeak =
                    meanCurve[i] > meanUpper ||
                    gradCurve[i] > gradUpper;

                // 相邻两行灰度变化幅度过大
                bool isSuddenChange =
                    Math.Abs(meanCurve[i] - meanCurve[i - 1]) >
                    (meanStd * 0.8);

                if (isPeak || isSuddenChange)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"异常点 Y={features[i].Y}, " +
                        $"Mean={meanCurve[i]:F2}, " +
                        $"Gradient={gradCurve[i]:F2}, " +
                        $"MeanUpper={meanUpper:F2}, " +
                        $"GradUpper={gradUpper:F2}, " +
                        $"SuddenChange={isSuddenChange}");
                }

                // 当前实际采用的异常判断条件
                bool isCurrentAnomaly = isPeak;

                if (isCurrentAnomaly)
                {
                    if (!inAnomaly)
                    {
                        inAnomaly = true;
                        startY = features[i].Y;
                    }

                    // 发现异常，重置正常间隔计数
                    normalGapCount = 0;
                }
                else if (inAnomaly)
                {
                    normalGapCount++;

                    // 连续正常行超过允许数量，结束当前异常区域
                    if (normalGapCount > maxNormalGap)
                    {
                        inAnomaly = false;

                        int endIndex = i - normalGapCount;
                        int endY = features[endIndex].Y;

                        if (endY - startY >= 5)
                            anomalies.Add((startY, endY));

                        normalGapCount = 0;
                    }
                }
            }


            // ==================== 6. 处理末尾未结束的异常区域 ====================

            if (inAnomaly)
            {
                int endIndex = features.Count - 1 - normalGapCount;

                if (endIndex >= 0)
                {
                    int endY = features[endIndex].Y;

                    if (endY - startY >= 5)
                        anomalies.Add((startY, endY));
                }
            }

            return anomalies;
        }


        /// <summary>
        /// 根据波形检测得到的异常 Y 区间，定位螺杆表面的二维缺陷区域。
        /// 通过高梯度像素提取候选区域，并合并相邻定位框。
        /// </summary>
        /// <param name="shaftRegion">螺杆图像区域。</param>
        /// <param name="shaftMask">螺杆区域掩膜。</param>
        /// <param name="anomalies">异常 Y 坐标区间。</param>
        /// <param name="originalStartY">螺杆 ROI 在原图中的起始 Y 坐标。</param>
        /// <returns>螺杆划痕定位框，坐标为原图坐标。</returns>
        public List<Rect> LocateShaftDefects(
            Mat shaftRegion,
            Mat shaftMask,
            List<(int StartY, int EndY)> anomalies,
            int originalStartY)
        {
            var defectRects = new List<Rect>();
            var allCandidateRects = new List<Rect>();


            // ==================== 1. 输入检查 ====================

            if (shaftRegion == null || shaftRegion.Empty() ||
                shaftMask == null || shaftMask.Empty() ||
                shaftRegion.Size() != shaftMask.Size() ||
                anomalies == null || anomalies.Count == 0)
            {
                return defectRects;
            }


            // ==================== 2. 图像灰度与梯度计算 ====================

            using Mat gray = new Mat();

            if (shaftRegion.Channels() == 1)
                shaftRegion.CopyTo(gray);
            else
                Cv2.CvtColor(
                    shaftRegion,
                    gray,
                    ColorConversionCodes.BGR2GRAY);

            using Mat gradX = new Mat();
            using Mat gradY = new Mat();
            using Mat gradient = new Mat();

            Cv2.Sobel(gray, gradX, MatType.CV_32F, 1, 0, 3);
            Cv2.Sobel(gray, gradY, MatType.CV_32F, 0, 1, 3);

            Cv2.Magnitude(gradX, gradY, gradient);


            // ==================== 3. 根据异常区间提取候选区域 ====================

            foreach (var anomaly in anomalies)
            {
                // 将原图 Y 坐标转换为 ROI 局部坐标
                int startY = Math.Max(
                    0,
                    anomaly.StartY - originalStartY);

                int endY = Math.Min(
                    gray.Rows - 1,
                    anomaly.EndY - originalStartY);

                if (endY <= startY)
                    continue;

                using Mat candidateMask = new Mat(
                    gray.Rows,
                    gray.Cols,
                    MatType.CV_8UC1,
                    Scalar.Black);


                // 在异常区间内提取高梯度像素
                for (int y = startY; y <= endY; y++)
                {
                    for (int x = 0; x < gray.Cols; x++)
                    {
                        if (shaftMask.At<byte>(y, x) == 0)
                            continue;

                        float grad = gradient.At<float>(y, x);

                        if (grad >= 80)
                            candidateMask.Set<byte>(y, x, 255);
                    }
                }


                // ==================== 4. 形态学闭运算 ====================

                using Mat kernel = Cv2.GetStructuringElement(
                    MorphShapes.Rect,
                    new OpenCvSharp.Size(3, 3));

                Cv2.MorphologyEx(
                    candidateMask,
                    candidateMask,
                    MorphTypes.Close,
                    kernel);


                // ==================== 5. 查找候选轮廓 ====================

                Cv2.FindContours(
                    candidateMask,
                    out OpenCvSharp.Point[][] contours,
                    out _,
                    RetrievalModes.External,
                    ContourApproximationModes.ApproxSimple);

                foreach (var contour in contours)
                {
                    Rect rect = Cv2.BoundingRect(contour);

                    // 过滤过小的独立亮点和噪声
                    if (rect.Width < 4 ||
                        rect.Height < 4 ||
                        rect.Width * rect.Height < 25)
                    {
                        continue;
                    }

                    // 转换为原图坐标
                    allCandidateRects.Add(new Rect(
                        rect.X,
                        rect.Y + originalStartY,
                        rect.Width,
                        rect.Height));
                }
            }


            // ==================== 6. 候选框排序 ====================

            allCandidateRects = allCandidateRects
                .OrderBy(r => r.Y)
                .ToList();


            // ==================== 7. 合并相邻候选框 ====================

            foreach (var rect in allCandidateRects)
            {
                bool merged = false;

                for (int i = 0; i < defectRects.Count; i++)
                {
                    Rect existing = defectRects[i];

                    // 判断两个矩形在 X、Y 方向是否相邻或重叠
                    bool closeX =
                        rect.X <= existing.Right + 8 &&
                        rect.Right >= existing.X - 8;

                    bool closeY =
                        rect.Y <= existing.Bottom + 12 &&
                        rect.Bottom >= existing.Y - 12;

                    if (closeX && closeY)
                    {
                        int left = Math.Min(existing.X, rect.X);
                        int top = Math.Min(existing.Y, rect.Y);
                        int right = Math.Max(existing.Right, rect.Right);
                        int bottom = Math.Max(existing.Bottom, rect.Bottom);

                        defectRects[i] = new Rect(
                            left,
                            top,
                            right - left,
                            bottom - top);

                        merged = true;
                        break;
                    }
                }

                if (!merged)
                    defectRects.Add(rect);
            }

            return defectRects;
        }


        // ==================== 螺杆区域计算 ====================

        /// <summary>
        /// 计算螺杆主体区域，并动态排除工件实际尾部。
        /// </summary>
        /// <param name="mask">工件掩膜。</param>
        /// <param name="dimensions">工件尺寸数据。</param>
        /// <returns>螺杆区域矩形，计算失败时返回 null。</returns>
        private Rect? GetShaftRect(
            Mat mask,
            DimensionResult dimensions)
        {
            if (mask == null || mask.Empty() || dimensions == null)
                return null;


            // ==================== 1. 确定螺杆起始位置 ====================

            int shaftStartY = dimensions.HeadEndY + 5;

            if (shaftStartY < 0 || shaftStartY >= mask.Rows)
                return null;


            // ==================== 2. 搜索工件实际尾部 ====================

            int lastObjectY = -1;

            for (int y = mask.Rows - 1; y >= shaftStartY; y--)
            {
                bool hasObject = false;

                for (int x = 0; x < mask.Cols; x++)
                {
                    if (mask.At<byte>(y, x) > 0)
                    {
                        hasObject = true;
                        break;
                    }
                }

                if (hasObject)
                {
                    lastObjectY = y;
                    break;
                }
            }

            if (lastObjectY < 0)
                return null;


            // ==================== 3. 排除螺杆尾部区域 ====================

            // 从工件真正的尾部向上排除 25 像素
            int tailOffset = 25;

            int shaftEndY = lastObjectY - tailOffset + 1;

            int shaftHeight = shaftEndY - shaftStartY;

            if (shaftHeight <= 20)
                return null;


            // ==================== 4. 返回螺杆区域 ====================

            return new Rect(
                0,
                shaftStartY,
                mask.Cols,
                shaftHeight);
        }


        // ==================== 螺杆脏污检测 ====================

        /// <summary>
        /// 检测螺杆表面脏污区域。
        /// 通过平滑三条特征曲线，检测持续的整体下降区域。
        /// </summary>
        /// <param name="features">螺杆逐行特征数据。</param>
        /// <returns>脏污区域的原图 Y 坐标范围。</returns>
        public List<(int StartY, int EndY)> FindContaminationRegions(
            List<ShaftRowFeature> features)
        {
            var results = new List<(int StartY, int EndY)>();

            if (features == null || features.Count < 21)
                return results;


            // ==================== 1. 检测参数 ====================

            const int smoothingWindow = 21;
            const int minRegionLength = 15;
            const int allowedGap = 5;
            const double dropRatio = 0.75;

            int count = features.Count;


            // ==================== 2. 提取三条特征曲线 ====================

            double[] meanValues = features.Select(f => f.Mean).ToArray();
            double[] stdValues = features.Select(f => f.StdDev).ToArray();
            double[] gradValues = features.Select(f => f.Gradient).ToArray();


            // ==================== 3. 滑动平均平滑 ====================

            double[] Smooth(double[] values)
            {
                double[] smoothed = new double[values.Length];
                int halfWindow = smoothingWindow / 2;

                for (int i = 0; i < values.Length; i++)
                {
                    int start = Math.Max(0, i - halfWindow);
                    int end = Math.Min(
                        values.Length - 1,
                        i + halfWindow);

                    double sum = 0;
                    int n = 0;

                    for (int j = start; j <= end; j++)
                    {
                        sum += values[j];
                        n++;
                    }

                    smoothed[i] = sum / n;
                }

                return smoothed;
            }

            double[] smoothMean = Smooth(meanValues);
            double[] smoothStd = Smooth(stdValues);
            double[] smoothGrad = Smooth(gradValues);


            // ==================== 4. 计算三条曲线的参考中位数 ====================

            double GetMedian(double[] values)
            {
                double[] sorted = values.OrderBy(v => v).ToArray();
                int middle = sorted.Length / 2;

                if (sorted.Length % 2 == 0)
                    return (sorted[middle - 1] + sorted[middle]) / 2.0;

                return sorted[middle];
            }

            double meanReference = GetMedian(smoothMean);
            double stdReference = GetMedian(smoothStd);
            double gradReference = GetMedian(smoothGrad);


            // ==================== 5. 计算三条曲线的低值阈值 ====================

            double meanLower = meanReference * dropRatio;
            double stdLower = stdReference * dropRatio;
            double gradLower = gradReference * dropRatio;


            // ==================== 6. 判断持续低值区域 ====================

            bool[] isLow = new bool[count];

            for (int i = 0; i < count; i++)
            {
                bool meanLow = smoothMean[i] < meanLower;
                bool stdLow = smoothStd[i] < stdLower;
                bool gradLow = smoothGrad[i] < gradLower;

                // 三条曲线同时低于阈值，才标记为低值行
                isLow[i] = meanLow && stdLow && gradLow;
            }


            // ==================== 7. 合并相邻低值区域 ====================

            int startIndex = -1;
            int lastLowIndex = -1;

            for (int i = 0; i < count; i++)
            {
                if (isLow[i])
                {
                    if (startIndex < 0)
                    {
                        startIndex = i;
                    }
                    else if (features[i].Y - features[lastLowIndex].Y
                             > allowedGap + 1)
                    {
                        // 保存上一个低值区域
                        int regionLength =
                            features[lastLowIndex].Y -
                            features[startIndex].Y + 1;

                        if (regionLength >= minRegionLength)
                        {
                            results.Add((
                                features[startIndex].Y,
                                features[lastLowIndex].Y));
                        }

                        startIndex = i;
                    }

                    lastLowIndex = i;
                }
            }


            // ==================== 8. 保存最后一个低值区域 ====================

            if (startIndex >= 0 && lastLowIndex >= startIndex)
            {
                int regionLength =
                    features[lastLowIndex].Y -
                    features[startIndex].Y + 1;

                if (regionLength >= minRegionLength)
                {
                    results.Add((
                        features[startIndex].Y,
                        features[lastLowIndex].Y));
                }
            }

            return results;
        }


        /// <summary>
        /// 根据脏污纵向区间和螺杆掩膜生成定位框。
        /// 返回的矩形坐标为原图坐标。
        /// </summary>
        /// <param name="shaftMask">螺杆区域掩膜。</param>
        /// <param name="contaminationRegions">脏污纵向区间。</param>
        /// <param name="originalStartY">螺杆 ROI 在原图中的起始 Y 坐标。</param>
        /// <returns>螺杆脏污定位框。</returns>
        public List<OpenCvSharp.Rect> LocateShaftContaminationRects(
            Mat shaftMask,
            List<(int StartY, int EndY)> contaminationRegions,
            int originalStartY)
        {
            var rects = new List<OpenCvSharp.Rect>();

            if (shaftMask == null || shaftMask.Empty() ||
                contaminationRegions == null ||
                contaminationRegions.Count == 0)
            {
                return rects;
            }


            // ==================== 1. 遍历脏污区域 ====================

            foreach (var region in contaminationRegions)
            {
                // 将原图 Y 坐标转换为 shaftMask 局部坐标
                int localStartY = region.StartY - originalStartY;
                int localEndY = region.EndY - originalStartY;


                // ==================== 2. 限制有效 Y 坐标范围 ====================

                localStartY = Math.Max(0, localStartY);
                localEndY = Math.Min(
                    shaftMask.Rows - 1,
                    localEndY);

                if (localStartY > localEndY)
                    continue;


                // ==================== 3. 获取螺杆轮廓横向范围 ====================

                int minX = shaftMask.Cols;
                int maxX = -1;

                for (int y = localStartY; y <= localEndY; y++)
                {
                    for (int x = 0; x < shaftMask.Cols; x++)
                    {
                        if (shaftMask.At<byte>(y, x) > 0)
                        {
                            minX = Math.Min(minX, x);
                            maxX = Math.Max(maxX, x);
                        }
                    }
                }

                if (maxX < minX)
                    continue;


                // ==================== 4. 生成原图坐标定位框 ====================

                int width = maxX - minX + 1;
                int height = localEndY - localStartY + 1;

                rects.Add(new OpenCvSharp.Rect(
                    minX,
                    originalStartY + localStartY,
                    width,
                    height));
            }

            return rects;
        }
    }
}
