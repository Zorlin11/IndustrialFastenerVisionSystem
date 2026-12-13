
using IndustrialFastenerVisionSystem.Models;
using IndustrialFastenerVisionSystem.Models.Defects;
using OpenCvSharp;
using System.Diagnostics;

namespace IndustrialFastenerVisionSystem.Algorithms
{
    /// <summary>
    /// 头部表面特征分析器。
    /// 负责检测紧固件头部的划痕和脏污缺陷。
    /// </summary>
    public class HeadFeatureAnalyzer
    {
        // ==================== 头部划痕检测 ====================

        /// <summary>
        /// 检测头部划痕缺陷。
        /// 根据头部灰度残差、反光排除区域及连通域特征筛选划痕。
        /// </summary>
        /// <param name="grayImage">最终校正后的灰度图像。</param>
        /// <param name="pureMask">工件纯净掩膜。</param>
        /// <param name="dims">工件尺寸数据，用于定位头部范围。</param>
        /// <returns>头部划痕检测结果。</returns>
        public HeadDefectResult DetectHeadDefects(
            Mat grayImage,
            Mat pureMask,
            DimensionResult dims)
        {
            var result = new HeadDefectResult();

            if (grayImage == null || pureMask == null || dims == null)
                return result;


            // ==================== 1. 提取头部 ROI ====================

            int left = dims.BoundingLeft;
            int right = dims.BoundingRight;
            int top = dims.BoundingTop;
            int bottom = dims.HeadEndY;

            int width = right - left;
            int height = bottom - top;

            // 检查基础区域尺寸
            if (width <= 20 || height <= 20)
                return result;

            // 防止 ROI 超出图像边界
            Rect headRect = new Rect(left, top, width, height);

            headRect.Intersect(
                new Rect(0, 0, grayImage.Width, grayImage.Height));

            if (headRect.Width <= 20 || headRect.Height <= 20)
                return result;

            // 提取头部灰度图
            result.HeadGray = new Mat(grayImage, headRect).Clone();

            // 保存头部 ROI 在原图中的起始坐标
            result.HeadOriginX = headRect.X;
            result.HeadOriginY = headRect.Y;

            using Mat headMask = new Mat(pureMask, headRect);

            Debug.WriteLine(
                $"Head ROI：Width={result.HeadGray.Width}, " +
                $"Height={result.HeadGray.Height}");

            Debug.WriteLine(
                $"Head ROI 原图坐标：X={headRect.X}, Y={headRect.Y}");


            // ==================== 2. 高斯背景与残差计算 ====================

            using Mat background = new Mat();

            Cv2.GaussianBlur(
                result.HeadGray,
                background,
                new OpenCvSharp.Size(0, 0),
                15);

            result.ResidualImage = new Mat();

            Cv2.Subtract(
                result.HeadGray,
                background,
                result.ResidualImage);


            // ==================== 3. 创建正常反光屏蔽区域 ====================

            using Mat reflectionMask = new Mat(
                result.HeadGray.Size(),
                MatType.CV_8UC1,
                Scalar.Black);

            // 反光区域配置，采用归一化坐标。
            // 坐标顺序：X、Y、Width、Height。

            // 左侧交界侧棱
            var leftReflection = new Rect(
                (int)(result.HeadGray.Width * 0.20),
                (int)(result.HeadGray.Height * 0.20),
                (int)(result.HeadGray.Width * 0.10),
                (int)(result.HeadGray.Height * 0.75));

            // 右侧交界侧棱
            var rightReflection = new Rect(
                (int)(result.HeadGray.Width * 0.68),
                (int)(result.HeadGray.Height * 0.20),
                (int)(result.HeadGray.Width * 0.10),
                (int)(result.HeadGray.Height * 0.75));

            // 上侧端面边缘
            var topReflection = new Rect(
                (int)(result.HeadGray.Width * 0.20),
                (int)(result.HeadGray.Height * 0.10),
                (int)(result.HeadGray.Width * 0.59),
                (int)(result.HeadGray.Height * 0.12));

            // 下侧端面边缘
            var bottomReflection = new Rect(
                (int)(result.HeadGray.Width * 0.20),
                (int)(result.HeadGray.Height * 0.90),
                (int)(result.HeadGray.Width * 0.59),
                (int)(result.HeadGray.Height * 0.10));

            // 将正常反光区域写入屏蔽掩膜
            Cv2.Rectangle(reflectionMask, leftReflection, Scalar.White, -1);
            Cv2.Rectangle(reflectionMask, rightReflection, Scalar.White, -1);
            Cv2.Rectangle(reflectionMask, topReflection, Scalar.White, -1);
            Cv2.Rectangle(reflectionMask, bottomReflection, Scalar.White, -1);


            // ==================== 4. 候选区域提取与过滤 ====================

            result.CandidateMask = new Mat();

            // 提取亮度残差中的高亮候选区域
            Cv2.Threshold(
                result.ResidualImage,
                result.CandidateMask,
                40,
                255,
                ThresholdTypes.Binary);

            // 限制在工件头部掩膜范围内
            Cv2.BitwiseAnd(
                result.CandidateMask,
                headMask,
                result.CandidateMask);

            // 排除正常反光区域
            using Mat validMask = new Mat();

            Cv2.BitwiseNot(reflectionMask, validMask);

            Cv2.BitwiseAnd(
                result.CandidateMask,
                validMask,
                result.CandidateMask);

            // 使用竖向和横向长条结构元素过滤边缘直线高光
            using Mat kernelLine = Cv2.GetStructuringElement(
                MorphShapes.Rect,
                new OpenCvSharp.Size(1, 7));

            using Mat kernelLineH = Cv2.GetStructuringElement(
                MorphShapes.Rect,
                new OpenCvSharp.Size(7, 1));

            // 连续执行两次开运算
            Cv2.MorphologyEx(
                result.CandidateMask,
                result.CandidateMask,
                MorphTypes.Open,
                kernelLine);

            Cv2.MorphologyEx(
                result.CandidateMask,
                result.CandidateMask,
                MorphTypes.Open,
                kernelLineH);


            // ==================== 5. 连通域分析与缺陷筛选 ====================

            Cv2.FindContours(
                result.CandidateMask,
                out OpenCvSharp.Point[][] contours,
                out _,
                RetrievalModes.External,
                ContourApproximationModes.ApproxSimple);

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);

                // 过滤面积过小或过大的候选区域
                if (area < 30 || area > 2000)
                    continue;

                Rect rect = Cv2.BoundingRect(contour);

                // 计算区域长宽比
                double aspectRatio =
                    (double)Math.Max(rect.Width, rect.Height) /
                    Math.Min(rect.Width, rect.Height);

                // 过滤细长区域，排除边缘反光干扰
                if (aspectRatio > 3.5)
                    continue;

                // 转换为原图坐标
                Rect absoluteRect = new Rect(
                    rect.X + left,
                    rect.Y + top,
                    rect.Width,
                    rect.Height);

                // 防止定位框超出原图边界
                absoluteRect.Intersect(
                    new Rect(0, 0, grayImage.Width, grayImage.Height));

                result.DefectRects.Add(absoluteRect);
            }

            // 更新划痕检测结果
            result.DefectCount = result.DefectRects.Count;
            result.HasDefect = result.DefectCount > 0;

            return result;
        }


        // ==================== 头部脏污检测 ====================

        // ==================== 1. 反光排除掩膜 ====================

        /// <summary>
        /// 创建头部脏污检测的反光排除掩膜。
        /// 白色区域表示需要从脏污检测中排除的正常反光区域。
        /// </summary>
        /// <param name="headGray">头部灰度图像。</param>
        /// <returns>反光排除掩膜。</returns>
        public Mat CreateHeadContaminationReflectionMask(Mat headGray)
        {
            if (headGray == null || headGray.Empty())
                return new Mat();

            int w = headGray.Width;
            int h = headGray.Height;

            Mat reflectionMask = new Mat(
                headGray.Size(),
                MatType.CV_8UC1,
                Scalar.Black);


            // 1. 左右两条侧棱反光区域

            int leftEdgeX = (int)(w * 0.25);
            int rightEdgeX = (int)(w * 0.74);

            int leftEdgeWidth = Math.Max(5, (int)(w * 0.04));
            int rightEdgeWidth = Math.Max(12, (int)(w * 0.08));

            // 左侧侧棱
            Cv2.Rectangle(
                reflectionMask,
                new Rect(
                    leftEdgeX - leftEdgeWidth / 2,
                    0,
                    leftEdgeWidth,
                    h),
                Scalar.White,
                -1);

            // 右侧侧棱
            Cv2.Rectangle(
                reflectionMask,
                new Rect(
                    rightEdgeX - rightEdgeWidth / 2,
                    0,
                    rightEdgeWidth,
                    h),
                Scalar.White,
                -1);


            // 2. 上下倒角反光区域

            int topChamferHeight = Math.Max(5, (int)(h * 0.12));
            int bottomChamferHeight = Math.Max(5, (int)(h * 0.12));

            // 上边缘
            Cv2.Rectangle(
                reflectionMask,
                new Rect(0, 0, w, topChamferHeight),
                Scalar.White,
                -1);

            // 下边缘
            Cv2.Rectangle(
                reflectionMask,
                new Rect(
                    0,
                    h - bottomChamferHeight,
                    w,
                    bottomChamferHeight),
                Scalar.White,
                -1);

            return reflectionMask;
        }


        // ==================== 2. 脏污候选区域提取 ====================

        /// <summary>
        /// 提取头部脏污候选区域。
        /// 兼容原有单参数调用方式。
        /// </summary>
        /// <param name="headGray">头部灰度图像。</param>
        /// <returns>脏污候选区域掩膜。</returns>
        public Mat ExtractHeadContaminationCandidates(Mat headGray)
        {
            using Mat thresholdMask = new Mat();

            return ExtractHeadContaminationCandidates(
                headGray,
                thresholdMask);
        }

        /// <summary>
        /// 提取头部脏污候选区域，同时输出阈值分割结果。
        /// 根据三个表面的不同灰度特征分别进行阈值分割。
        /// </summary>
        /// <param name="headGray">头部灰度图像。</param>
        /// <param name="thresholdMask">用于保存阈值分割结果的掩膜。</param>
        /// <returns>最终脏污候选区域掩膜。</returns>
        public Mat ExtractHeadContaminationCandidates(
            Mat headGray,
            Mat thresholdMask)
        {
            if (headGray == null || headGray.Empty())
                return new Mat();

            int w = headGray.Width;
            int h = headGray.Height;


            // ==================== 初始化检测掩膜 ====================

            // 初始化阈值分割图
            thresholdMask.Create(
                headGray.Size(),
                MatType.CV_8UC1);

            thresholdMask.SetTo(Scalar.Black);

            // 创建最终脏污候选掩膜
            Mat candidateMask = new Mat(
                headGray.Size(),
                MatType.CV_8UC1,
                Scalar.Black);


            // ==================== 三个表面的 ROI 配置 ====================

            Rect[] faces =
            {
                // 左侧面
                new Rect(
                    (int)(w * 0.01),
                    (int)(h * 0.25),
                    (int)(w * 0.20),
                    (int)(h * 0.73)),

                // 正面
                new Rect(
                    (int)(w * 0.26),
                    (int)(h * 0.19),
                    (int)(w * 0.44),
                    (int)(h * 0.79)),

                // 右侧面
                new Rect(
                    (int)(w * 0.75),
                    (int)(h * 0.25),
                    (int)(w * 0.23),
                    (int)(h * 0.73))
            };

            // 三个表面各自独立的灰度阈值
            int[] thresholds = { 20, 43, 20 };


            // ==================== 初始化反光排除与形态学参数 ====================

            using Mat reflectionMask =
                CreateHeadContaminationReflectionMask(headGray);

            // 形态学闭运算结构元素
            using Mat closeKernel = Cv2.GetStructuringElement(
                MorphShapes.Rect,
                new OpenCvSharp.Size(7, 5));


            // ==================== 分别处理三个表面 ====================

            for (int i = 0; i < faces.Length; i++)
            {
                Rect validFace = faces[i];

                // 防止 ROI 超出图像边界
                validFace.Intersect(
                    new Rect(0, 0, w, h));

                if (validFace.Width <= 0 || validFace.Height <= 0)
                    continue;

                using Mat roi = new Mat(headGray, validFace);
                using Mat binary = new Mat();


                // 1. 提取暗色区域

                // 默认使用对应表面的原始阈值
                double currentThreshold = thresholds[i];

                // 仅对头部正面进行动态阈值调整
                if (i == 1)
                {
                    double median = CalculateMedian(roi);

                    currentThreshold = 30 + 0.5 * (median - 53);

                    // 限制动态阈值范围
                    currentThreshold = Math.Clamp(
                        currentThreshold,
                        25,
                        50);

                    Debug.WriteLine(
                        $"[头部中间面动态阈值] " +
                        $"Median={median:F2}, " +
                        $"Threshold={currentThreshold:F2}");
                }

                Cv2.Threshold(
                    roi,
                    binary,
                    currentThreshold,
                    255,
                    ThresholdTypes.BinaryInv);


                // 2. 闭运算，连接局部候选区域

                Cv2.MorphologyEx(
                    binary,
                    binary,
                    MorphTypes.Close,
                    closeKernel);


                // 3. 保存反光排除前的阈值分割结果

                using Mat thresholdDestination = new Mat(
                    thresholdMask,
                    validFace);

                binary.CopyTo(thresholdDestination);


                // 4. 排除侧棱和上下倒角反光区域

                using Mat roiReflectionMask =
                    new Mat(reflectionMask, validFace);

                using Mat validMask = new Mat();

                Cv2.BitwiseNot(
                    roiReflectionMask,
                    validMask);

                Cv2.BitwiseAnd(
                    binary,
                    validMask,
                    binary);


                // 5. 将处理结果写入最终候选掩膜

                using Mat destination = new Mat(
                    candidateMask,
                    validFace);

                binary.CopyTo(destination);
            }

            return candidateMask;
        }


        // ==================== 3. 脏污连通域分析 ====================

        /// <summary>
        /// 分析头部脏污候选区域，提取连通域几何及灰度特征。
        /// 同时将局部定位框转换为原始图像坐标。
        /// </summary>
        /// <param name="headGray">头部灰度图像。</param>
        /// <param name="originX">头部 ROI 在原图中的起始 X 坐标。</param>
        /// <param name="originY">头部 ROI 在原图中的起始 Y 坐标。</param>
        /// <returns>头部脏污检测结果。</returns>
        public HeadContaminationResult AnalyzeHeadContamination(
            Mat headGray,
            int originX,
            int originY)
        {
            var result = new HeadContaminationResult();

            if (headGray == null || headGray.Empty())
                return result;


            // ==================== 1. 提取脏污候选掩膜 ====================

            result.ThresholdMask = new Mat();

            result.CandidateMask =
                ExtractHeadContaminationCandidates(
                    headGray,
                    result.ThresholdMask);

            if (result.CandidateMask.Empty())
                return result;


            // ==================== 2. 查找外部轮廓 ====================

            Cv2.FindContours(
                result.CandidateMask,
                out OpenCvSharp.Point[][] contours,
                out _,
                RetrievalModes.External,
                ContourApproximationModes.ApproxSimple);

            int regionId = 1;


            // ==================== 3. 遍历候选区域 ====================

            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);

                // 过滤面积过小的候选区域
                if (area < 200)
                    continue;


                // ==================== 4. 获取区域外接矩形 ====================

                Rect boundingBox = Cv2.BoundingRect(contour);

                Rect validRect = boundingBox;

                validRect.Intersect(
                    new Rect(0, 0, headGray.Width, headGray.Height));

                if (validRect.Width <= 0 || validRect.Height <= 0)
                    continue;


                // ==================== 5. 过滤侧棱附近的细长误检 ====================

                bool nearSideEdge =
                    validRect.X < headGray.Width * 0.30 ||
                    validRect.Right > headGray.Width * 0.70;

                double aspectRatio =
                    (double)validRect.Width / validRect.Height;

                bool isThinRegion =
                    validRect.Width <= 8 &&
                    validRect.Height >= 20 &&
                    aspectRatio < 0.20;

                // 仅过滤同时满足位置和形态条件的区域
                if (nearSideEdge && isThinRegion)
                    continue;


                // ==================== 6. 过滤上下边缘的横向细长区域 ====================

                bool nearTopOrBottom =
                    validRect.Y < headGray.Height * 0.15 ||
                    validRect.Bottom > headGray.Height * 0.85;

                double horizontalAspectRatio =
                    (double)validRect.Width / validRect.Height;

                bool isHorizontalThinRegion =
                    validRect.Width >= headGray.Width * 0.25 &&
                    horizontalAspectRatio > 6.0;

                // 仅过滤靠近上下边缘且横向延伸明显的区域
                if (nearTopOrBottom && isHorizontalThinRegion)
                    continue;


                // ==================== 7. 提取区域灰度信息 ====================

                using Mat grayROI = new Mat(headGray, validRect);

                // 创建局部掩膜，只统计轮廓内部像素
                using Mat regionMask = new Mat(
                    validRect.Size,
                    MatType.CV_8UC1,
                    Scalar.Black);

                // 将原始轮廓坐标转换为局部 ROI 坐标
                OpenCvSharp.Point[] localContour =
                    new OpenCvSharp.Point[contour.Length];

                for (int i = 0; i < contour.Length; i++)
                {
                    localContour[i] = new OpenCvSharp.Point(
                        contour[i].X - validRect.X,
                        contour[i].Y - validRect.Y);
                }

                // 填充轮廓内部区域
                Cv2.DrawContours(
                    regionMask,
                    new OpenCvSharp.Point[][] { localContour },
                    0,
                    Scalar.White,
                    -1);

                // 计算脏污区域内部的平均灰度
                double meanGray = Cv2.Mean(
                    grayROI,
                    regionMask).Val0;


                // ==================== 8. 保存区域特征 ====================

                var region = new HeadContaminationRegion
                {
                    RegionId = regionId,

                    // 头部 ROI 局部坐标
                    BoundingBox = boundingBox,

                    // 转换为原图坐标
                    OriginalBoundingBox = new Rect(
                        boundingBox.X + originX,
                        boundingBox.Y + originY,
                        boundingBox.Width,
                        boundingBox.Height),

                    Area = area,
                    Width = boundingBox.Width,
                    Height = boundingBox.Height,
                    AspectRatio = aspectRatio,
                    MeanGray = meanGray
                };

                result.Regions.Add(region);
                regionId++;
            }

            return result;
        }


        // ==================== 通用灰度统计方法 ====================

        /// <summary>
        /// 计算灰度图像中所有像素的中位数。
        /// </summary>
        /// <param name="grayImage">输入灰度图像。</param>
        /// <returns>灰度中位数。</returns>
        private double CalculateMedian(Mat grayImage)
        {
            using Mat validPixels = new Mat();

            grayImage.CopyTo(validPixels);

            validPixels.GetArray(out byte[] values);

            Array.Sort(values);

            int middle = values.Length / 2;

            // 偶数个像素：取中间两个灰度值的平均值
            if (values.Length % 2 == 0)
            {
                return (values[middle - 1] + values[middle]) / 2.0;
            }

            // 奇数个像素：直接取中间灰度值
            return values[middle];
        }
    }
}
