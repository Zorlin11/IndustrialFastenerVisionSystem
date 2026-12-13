using OpenCvSharp;
using Point = OpenCvSharp.Point;
using Size = OpenCvSharp.Size;

namespace IndustrialFastenerVisionSystem.Services
{
    /// <summary>
    /// 图像处理服务。
    /// 负责基础图像预处理、最大轮廓提取以及工件掩膜生成。
    /// </summary>
    public class ImageProcessService
    {
        // ==================== 图像预处理 ====================

        /// <summary>
        /// 对原始图像进行灰度化、高斯滤波和二值化处理。
        /// </summary>
        /// <param name="originalImage">输入的原始彩色图像。</param>
        /// <returns>处理后的二值图像，调用方负责释放。</returns>
        public Mat Preprocess(Mat originalImage)
        {
            if (originalImage == null || originalImage.Empty())
                return null;

            // 1. BGR 转灰度图
            using Mat gray = new Mat();

            Cv2.CvtColor(
                originalImage,
                gray,
                ColorConversionCodes.BGR2GRAY
            );

            // 2. 高斯滤波，抑制图像噪声
            using Mat blurred = new Mat();

            Cv2.GaussianBlur(
                gray,
                blurred,
                new Size(5, 5),
                0
            );

            // 3. 固定阈值二值化
            Mat binary = new Mat();

            Cv2.Threshold(
                blurred,
                binary,
                60,
                255,
                ThresholdTypes.BinaryInv
            );

            return binary;
        }

        // ==================== 最大轮廓提取 ====================

        /// <summary>
        /// 提取二值图像中面积最大的外部轮廓，
        /// 并生成对应的工件掩膜和外接矩形。
        /// </summary>
        /// <param name="binaryImage">输入二值图像。</param>
        /// <returns>
        /// 最大轮廓、工件掩膜和外接矩形。
        /// objectMask 由调用方负责释放。
        /// </returns>
        public (
            Point[]? maxContour,
            Mat objectMask,
            Rect boundingRect
        ) GetMaxContourInfo(Mat binaryImage)
        {
            if (binaryImage == null || binaryImage.Empty())
                return (null, null, default);

            // 1. 克隆二值图，避免修改输入图像
            using Mat contourImage = binaryImage.Clone();

            // 2. 创建闭运算结构元素
            using Mat kernel = Cv2.GetStructuringElement(
                MorphShapes.Rect,
                new Size(5, 5)
            );

            // 3. 闭运算，连接邻近区域并填补小间隙
            Cv2.MorphologyEx(
                contourImage,
                contourImage,
                MorphTypes.Close,
                kernel
            );

            // 4. 提取外部轮廓
            Cv2.FindContours(
                contourImage,
                out Point[][] contours,
                out _,
                RetrievalModes.External,
                ContourApproximationModes.ApproxSimple
            );

            // 没有检测到轮廓
            if (contours.Length == 0)
                return (null, null, default);

            // 5. 根据轮廓面积获取最大轮廓
            Point[] maxContour = contours
                .OrderByDescending(contour => Cv2.ContourArea(contour))
                .First();

            // 6. 计算最大轮廓的外接矩形
            Rect boundingRect = Cv2.BoundingRect(maxContour);

            // 7. 根据最大轮廓生成工件掩膜
            Mat objectMask = Mat.Zeros(
                binaryImage.Size(),
                MatType.CV_8UC1
            );

            Cv2.DrawContours(
                objectMask,
                new[] { maxContour },
                -1,
                Scalar.White,
                -1
            );

            // 将掩膜所有权交给调用方
            return (maxContour, objectMask, boundingRect);
        }
    }
}
