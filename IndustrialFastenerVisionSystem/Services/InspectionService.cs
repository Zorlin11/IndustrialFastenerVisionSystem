using IndustrialFastenerVisionSystem.Algorithms;
using IndustrialFastenerVisionSystem.Models;
using IndustrialFastenerVisionSystem.Models.Defects;
using OpenCvSharp;
using Point = OpenCvSharp.Point;

namespace IndustrialFastenerVisionSystem.Services
{
    /// <summary>
    /// 自动检测流水线服务。
    /// 负责图像预处理、姿态校正、尺寸测量、缺陷检测和最终结果分类。
    /// </summary>
    public class InspectionService
    {
        // ==================== 服务依赖 ====================

        private readonly ImageProcessService _imageService = new();
        private readonly WidthAnalysisService _widthService = new();
        private readonly RotationService _rotationService = new();
        private readonly CenterAxisService _axisService = new();
        private readonly MeasurementService _measureService = new();
        private readonly GeometryDefectDetector _geometryDefectDetector = new();

        // ==================== 自动检测主流程 ====================

        /// <summary>
        /// 执行完整的紧固件自动检测流程。
        /// </summary>
        /// <param name="originalImage">输入的原始图像。</param>
        /// <returns>包含图像、尺寸及缺陷信息的检测结果。</returns>
        public InspectionResult RunAutoPipeline(Mat originalImage)
        {
            var result = new InspectionResult();

            // 1. 基础图像预处理
            using Mat? binary = _imageService.Preprocess(originalImage);

            if (binary == null || binary.Empty())
                return Fail(result, "预处理失败");

            // 提取最大轮廓、工件掩膜和外接矩形
            var (contour, objectMask, rect) =
                _imageService.GetMaxContourInfo(binary);

            // 当前方法负责释放工件掩膜
            using Mat? mask = objectMask;

            if (contour == null || mask == null || mask.Empty())
                return Fail(result, "未找到工件轮廓");

            // 2. 根据最小外接矩形计算初始旋转角度
            RotatedRect rotatedRect = Cv2.MinAreaRect(contour);

            Point2f[] vertices = rotatedRect.Points();

            double maxEdgeLength = 0;
            Point2f bestVector = default;

            // 找到最小外接矩形的最长边
            for (int i = 0; i < 4; i++)
            {
                Point2f p1 = vertices[i];
                Point2f p2 = vertices[(i + 1) % 4];

                double dx = p2.X - p1.X;
                double dy = p2.Y - p1.Y;

                double length = Math.Sqrt(dx * dx + dy * dy);

                if (length > maxEdgeLength)
                {
                    maxEdgeLength = length;
                    bestVector = new Point2f((float)dx, (float)dy);
                }
            }

            // 计算工件倾斜角
            double angle =
                Math.Atan2(bestVector.Y, bestVector.X) * 180.0 / Math.PI;

            // 将角度限制在 -90° 至 90° 之间
            while (angle >= 90)
                angle -= 180;

            while (angle < -90)
                angle += 180;

            // 计算旋转至垂直方向所需的角度
            double rotationAngle = angle - 90;

            while (rotationAngle >= 90)
                rotationAngle -= 180;

            while (rotationAngle < -90)
                rotationAngle += 180;

            // 3. 初步旋转原图和工件掩膜
            Mat currentImage = _rotationService.RotateImage(
                originalImage,
                rotatedRect.Center,
                rotationAngle);

            Mat currentMask = _rotationService.RotateMask(
                mask,
                rotatedRect.Center,
                rotationAngle);

            // 检查旋转结果
            if (currentImage == null || currentMask == null)
            {
                currentImage?.Dispose();
                currentMask?.Dispose();

                return Fail(result, "旋转失败");
            }

            // 标记图像资源是否已经成功移交给检测结果
            bool ownershipTransferred = false;

            try
            {
                // 4. 头尾方向标准化
                var profile = _widthService.GetWidthProfile(currentMask);

                result.WidthProfile = profile;

                if (profile != null && profile.RowWidths.Count > 0)
                {
                    // 获取中间位置的宽度，作为螺杆宽度基准
                    int midIndex = profile.RowWidths.Count / 2;
                    double medianWidth = profile.RowWidths[midIndex];

                    // 头部宽度判定阈值
                    double headThreshold = medianWidth * 1.25;

                    // 上下各检查 35% 的行
                    int checkRange = profile.RowWidths.Count * 35 / 100;

                    int topHeadCount = 0;
                    int bottomHeadCount = 0;

                    // 统计上下两端的头部特征
                    for (int i = 0; i < checkRange; i++)
                    {
                        if (profile.RowWidths[i] > headThreshold)
                            topHeadCount++;

                        int bottomIndex = profile.RowWidths.Count - 1 - i;

                        if (profile.RowWidths[bottomIndex] > headThreshold)
                            bottomHeadCount++;
                    }

                    // 如果下半部分宽行更多，说明头部朝下，需要翻转
                    if (bottomHeadCount > topHeadCount)
                    {
                        _rotationService.Flip180(
                            ref currentImage,
                            ref currentMask);
                    }
                }

                // 5. 中心轴二次校正
                // 最多执行 3 次，每次根据中心轴倾角修正图像姿态
                for (int i = 0; i < 3; i++)
                {
                    CenterAxisResult? axisResult =
                        _axisService.DetectCenterAxis(currentMask);

                    if (axisResult == null)
                        return Fail(result, "中心轴检测失败！");

                    // 倾角足够小时停止校正
                    if (Math.Abs(axisResult.Angle) < 0.05)
                        break;

                    Point2f center = new Point2f(
                        currentImage.Width / 2.0f,
                        currentImage.Height / 2.0f
                    );

                    // 根据中心轴倾角创建新的图像和掩膜
                    Mat tempImg = _rotationService.RotateImage(
                        currentImage,
                        center,
                        -axisResult.Angle);

                    Mat tempMask = _rotationService.RotateMask(
                        currentMask,
                        center,
                        -axisResult.Angle);

                    // 检查旋转结果
                    if (tempImg == null || tempMask == null)
                    {
                        tempImg?.Dispose();
                        tempMask?.Dispose();

                        return Fail(result, "中心轴二次校正旋转失败！");
                    }

                    // 新图像创建成功后，释放旧图像
                    currentImage.Dispose();
                    currentMask.Dispose();

                    // 接管新图像和掩膜
                    currentImage = tempImg;
                    currentMask = tempMask;
                }

                // 6. 修复螺杆尾部轮廓缺口
                FillShaftTailGap(currentMask);

                // 7. 获取最终中心轴检测结果
                // 必须在所有姿态校正完成后执行
                CenterAxisResult? finalAxis =
                    _axisService.DetectCenterAxis(currentMask);

                if (finalAxis == null)
                    return Fail(result, "最终中心轴检测失败");

                // 保存最终图像和掩膜
                result.FinalImage = currentImage;
                result.FinalMask = currentMask;

                // 保存中心轴检测信息
                result.CenterAxis = finalAxis;
                result.CenterAxisAngle = finalAxis.Angle;
                result.CenterAxisMeanError = finalAxis.MeanError;
                result.ShaftWidth = finalAxis.EstimatedShaftWidth;

                // 8. 尺寸测量
                result.Dimensions = _measureService.Measure(
                    currentMask,
                    finalAxis);

                // 9. 缺陷检测
                result.LackingResult =
                    _geometryDefectDetector.DetectLacking(currentMask);

                result.OverCouplingResult =
                    _geometryDefectDetector.DetectOverCoupling(currentMask);

                // 只有尺寸数据有效时，才执行表面缺陷检测
                if (result.Dimensions != null)
                {
                    DetectSurfaceDefects(currentImage, currentMask, result);
                }

                // 10. 最终统一分类
                result.GeometryDefectType = ClassifyGeometryDefect(
                    result.LackingResult,
                    result.OverCouplingResult,
                    result.ShaftScratchRegions,
                    result.HeadDefectRects,
                    result.ShaftContaminationRects,
                    result.HeadContaminationResult
                );

                // 缺少螺栓头时，头部尺寸测量结果无效
                if (result.GeometryDefectType == GeometryDefectType.Lacking &&
                    result.Dimensions != null)
                {
                    result.Dimensions.HasValidHeadMeasurement = false;
                }

                // 检测成功
                result.Success = true;

                // 此时检测流程已经完成，将图像资源所有权交给结果对象
                ownershipTransferred = true;

                return result;
            }
            finally
            {
                // 检测未成功完成时，释放当前图像和掩膜
                if (!ownershipTransferred)
                {
                    currentImage.Dispose();
                    currentMask.Dispose();
                }
            }
        }

        // ==================== 表面缺陷检测 ====================

        /// <summary>
        /// 执行螺杆和头部的表面划痕、脏污检测。
        /// </summary>
        private void DetectSurfaceDefects(
            Mat currentImage,
            Mat currentMask,
            InspectionResult result)
        {
            // 转换为灰度图，供头部特征检测使用
            using Mat gray = new Mat();

            Cv2.CvtColor(
                currentImage,
                gray,
                ColorConversionCodes.BGR2GRAY);

            // 1. 螺杆表面检测
            DetectShaftDefects(currentImage, currentMask, result);

            // 2. 头部表面检测
            DetectHeadDefects(gray, currentMask, result);
        }

        /// <summary>
        /// 执行螺杆划痕和脏污检测。
        /// </summary>
        private void DetectShaftDefects(
            Mat currentImage,
            Mat currentMask,
            InspectionResult result)
        {
            var shaftAnalyzer = new ShaftFeatureAnalyzer();

            // 提取螺杆图像区域和对应掩膜
            using Mat? shaftRegion = shaftAnalyzer.ExtractShaftRegion(
                currentImage,
                result.Dimensions,
                currentMask);

            using Mat? shaftMask = shaftAnalyzer.ExtractShaftMask(
                currentMask,
                result.Dimensions);

            if (shaftRegion == null || shaftMask == null ||
                shaftRegion.Empty() || shaftMask.Empty())
            {
                return;
            }

            System.Diagnostics.Debug.WriteLine(
                $"螺杆区域：{shaftRegion.Width}×{shaftRegion.Height}，" +
                $"掩膜区域：{shaftMask.Width}×{shaftMask.Height}");

            // 特征分析使用的起始 Y 坐标
            int actualStartY = result.Dimensions.HeadEndY + 5;

            // 逐行提取螺杆特征
            var features = shaftAnalyzer.AnalyzeRows(
                shaftRegion,
                shaftMask,
                actualStartY);

            // 保存波形数据，供界面显示和后续分析使用
            result.ShaftProfileData = features;

            // 3. 螺杆划痕检测
            var rawAnomalies = shaftAnalyzer.FindAnomaliesEnhanced(
                features,
                sensitivity: 2.5);

            result.ShaftScratchRegions =
                new List<(int StartY, int EndY)>();

            if (rawAnomalies != null && rawAnomalies.Count > 0)
            {
                foreach (var anomaly in rawAnomalies)
                {
                    result.ShaftScratchRegions.Add(anomaly);
                }
            }

            // 4. 螺杆脏污检测
            result.ShaftContaminationRegions =
                shaftAnalyzer.FindContaminationRegions(features);

            // 根据脏污特征区间生成二维定位框
            result.ShaftContaminationRects =
                shaftAnalyzer.LocateShaftContaminationRects(
                    shaftMask,
                    result.ShaftContaminationRegions,
                    actualStartY);

            // 5. 根据波形异常区间生成划痕定位框
            result.ShaftDefectRects =
                shaftAnalyzer.LocateShaftDefects(
                    shaftRegion,
                    shaftMask,
                    result.ShaftScratchRegions,
                    actualStartY);

            System.Diagnostics.Debug.WriteLine(
                $"螺杆划痕数量：{result.ShaftScratchRegions.Count}，" +
                $"螺杆脏污数量：{result.ShaftContaminationRegions.Count}");
        }

        /// <summary>
        /// 执行头部划痕和脏污检测。
        /// </summary>
        private void DetectHeadDefects(
            Mat gray,
            Mat currentMask,
            InspectionResult result)
        {
            var headAnalyzer = new HeadFeatureAnalyzer();

            // 检测头部划痕，并在使用结束后释放检测结果中的临时图像
            using var headResult = headAnalyzer.DetectHeadDefects(
                gray,
                currentMask,
                result.Dimensions);

            // 1. 头部脏污检测
            result.HeadContaminationResult =
                headAnalyzer.AnalyzeHeadContamination(
                    headResult.HeadGray,
                    headResult.HeadOriginX,
                    headResult.HeadOriginY);

            // 输出头部脏污候选区域数量
            var contaminationResult = result.HeadContaminationResult;

            if (contaminationResult != null)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"头部脏污候选区域数量：{contaminationResult.Regions.Count}");
            }

            // 2. 保存头部划痕检测结果
            if (headResult.HasDefect)
            {
                result.HeadDefectRects = new List<Rect>(
                    headResult.DefectRects);
            }
        }

        // ==================== 最终缺陷分类 ====================

        /// <summary>
        /// 根据几何缺陷和表面缺陷检测结果确定最终分类。
        /// </summary>
        private GeometryDefectType ClassifyGeometryDefect(
            LackingDetectionResult lacking,
            OverCouplingDetectionResult overCoupling,
            List<(int StartY, int EndY)>? shaftScratchRegions,
            List<Rect>? headDefectRects,
            List<Rect>? shaftContaminationRects,
            HeadContaminationResult? headContaminationResult)
        {
            // 1. 任意一项几何检测失败，无法完成分类
            if (lacking == null || !lacking.Success ||
                overCoupling == null || !overCoupling.Success)
            {
                return GeometryDefectType.Unknown;
            }

            // 2. 两项几何检测同时发现缺陷，判定为冲突
            if (lacking.IsLacking && overCoupling.IsOverCoupling)
            {
                return GeometryDefectType.Conflict;
            }

            // 3. 缺少螺栓头
            if (lacking.IsLacking)
            {
                return GeometryDefectType.Lacking;
            }

            // 4. 过度耦合
            if (overCoupling.IsOverCoupling)
            {
                return GeometryDefectType.OverCoupling;
            }

            // 5. 检查表面划痕和脏污
            bool hasShaftScratch = shaftScratchRegions?.Count > 0;
            bool hasHeadScratch = headDefectRects?.Count > 0;

            bool hasShaftContamination = shaftContaminationRects?.Count > 0;

            bool hasHeadContamination =
                headContaminationResult?.Regions?.Count > 0;

            if (hasShaftScratch ||
                hasHeadScratch ||
                hasShaftContamination ||
                hasHeadContamination)
            {
                return GeometryDefectType.Scratch;
            }

            // 6. 所有检测均未发现缺陷
            return GeometryDefectType.Normal;
        }

        // ==================== 螺杆尾部轮廓修复 ====================

        /// <summary>
        /// 修复螺杆最底部的轮廓缺口。
        /// 根据掩膜中的白色像素范围，在尾部局部区域寻找左右边界并填补缺口。
        /// </summary>
        private void FillShaftTailGap(Mat mask)
        {
            if (mask == null || mask.Empty())
                return;

            // 1. 获取掩膜中所有白色像素的边界
            int minX = mask.Width;
            int maxX = 0;
            int minY = mask.Height;
            int maxY = -1;

            for (int y = 0; y < mask.Height; y++)
            {
                for (int x = 0; x < mask.Width; x++)
                {
                    if (mask.At<byte>(y, x) == 0)
                        continue;

                    minX = Math.Min(minX, x);
                    maxX = Math.Max(maxX, x);
                    minY = Math.Min(minY, y);
                    maxY = Math.Max(maxY, y);
                }
            }

            // 掩膜中没有有效前景
            if (maxY < 0)
                return;

            // 2. 计算工件中心位置和尾部搜索范围
            int centerX = (minX + maxX) / 2;

            int searchHeight = Math.Max(
                5,
                (maxY - minY) / 10);

            // 3. 从最底部向上寻找尾部缺口
            for (int y = maxY; y >= Math.Max(minY, maxY - searchHeight); y--)
            {
                int leftX = -1;
                int rightX = -1;

                // 从中心向左寻找白色像素
                for (int x = centerX; x >= minX; x--)
                {
                    if (mask.At<byte>(y, x) > 0)
                    {
                        leftX = x;
                        break;
                    }
                }

                // 从中心向右寻找白色像素
                for (int x = centerX; x <= maxX; x++)
                {
                    if (mask.At<byte>(y, x) > 0)
                    {
                        rightX = x;
                        break;
                    }
                }

                // 左右边界均找到，且中间存在缺口
                if (leftX >= 0 && rightX >= 0 && rightX > leftX + 1)
                {
                    Cv2.Line(
                        mask,
                        new Point(leftX, y),
                        new Point(rightX, y),
                        Scalar.White,
                        1
                    );

                    System.Diagnostics.Debug.WriteLine(
                        $"尾部轮廓修复：Y={y}，缺口宽度={rightX - leftX - 1}");

                    break;
                }
            }
        }

        // ==================== 检测失败处理 ====================

        /// <summary>
        /// 设置检测失败状态并返回检测结果。
        /// </summary>
        private InspectionResult Fail(
            InspectionResult result,
            string message)
        {
            result.Success = false;
            result.ErrorMessage = message;

            return result;
        }
    }
}
