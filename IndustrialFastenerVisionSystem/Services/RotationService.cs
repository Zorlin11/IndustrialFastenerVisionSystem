
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Services
{
    /// <summary>
    /// 图像旋转服务。
    /// 负责普通图像旋转、二值掩膜旋转以及 180 度翻转。
    /// </summary>
    public class RotationService
    {
        // ==================== 图像旋转 ====================

        /// <summary>
        /// 对普通图像执行仿射旋转。
        /// 使用线性插值，返回新的 Mat 对象。
        /// </summary>
        /// <param name="srcImage">输入图像。</param>
        /// <param name="center">旋转中心。</param>
        /// <param name="angle">旋转角度。</param>
        /// <returns>旋转后的图像，输入无效时返回 null。</returns>
        public Mat? RotateImage(
            Mat srcImage,
            Point2f center,
            double angle)
        {
            if (srcImage == null || srcImage.Empty())
                return null;

            using Mat rotationMatrix =
                Cv2.GetRotationMatrix2D(center, angle, 1.0);

            Mat rotated = new Mat();

            try
            {
                Cv2.WarpAffine(
                    srcImage,
                    rotated,
                    rotationMatrix,
                    srcImage.Size(),
                    InterpolationFlags.Linear,
                    BorderTypes.Constant,
                    Scalar.Black);

                return rotated;
            }
            catch
            {
                rotated.Dispose();
                throw;
            }
        }


        // ==================== 掩膜旋转 ====================

        /// <summary>
        /// 对二值掩膜执行仿射旋转。
        /// 使用最近邻插值，避免掩膜边缘出现灰度过渡。
        /// </summary>
        /// <param name="mask">输入二值掩膜。</param>
        /// <param name="center">旋转中心。</param>
        /// <param name="angle">旋转角度。</param>
        /// <returns>旋转后的掩膜，输入无效时返回 null。</returns>
        public Mat? RotateMask(
            Mat mask,
            Point2f center,
            double angle)
        {
            if (mask == null || mask.Empty())
                return null;

            using Mat rotationMatrix =
                Cv2.GetRotationMatrix2D(center, angle, 1.0);

            Mat rotated = new Mat();

            try
            {
                Cv2.WarpAffine(
                    mask,
                    rotated,
                    rotationMatrix,
                    mask.Size(),
                    InterpolationFlags.Nearest,
                    BorderTypes.Constant,
                    Scalar.Black);

                return rotated;
            }
            catch
            {
                rotated.Dispose();
                throw;
            }
        }


        // ==================== 180 度翻转 ====================

        /// <summary>
        /// 将图像和掩膜同时旋转 180 度。
        /// 旋转成功后释放原始 Mat，并替换为旋转结果。
        /// 如果旋转失败，则保留原始图像和掩膜。
        /// </summary>
        /// <param name="srcImage">需要翻转的原始图像。</param>
        /// <param name="srcMask">需要翻转的原始掩膜。</param>
        public void Flip180(
            ref Mat srcImage,
            ref Mat srcMask)
        {
            if (srcImage == null || srcMask == null)
                return;

            // 计算图像中心点
            Point2f center = new Point2f(
                srcImage.Width / 2.0f,
                srcImage.Height / 2.0f);

            Mat? flippedImage = null;
            Mat? flippedMask = null;

            try
            {
                // 分别旋转图像和掩膜
                flippedImage = RotateImage(
                    srcImage,
                    center,
                    180);

                flippedMask = RotateMask(
                    srcMask,
                    center,
                    180);

                // 任意一项旋转失败，都保留原始资源
                if (flippedImage == null || flippedMask == null)
                    return;

                // 释放原始资源
                srcImage.Dispose();
                srcMask.Dispose();

                // 替换为旋转后的结果
                srcImage = flippedImage;
                srcMask = flippedMask;

                // 所有权已经转移，不再由局部变量释放
                flippedImage = null;
                flippedMask = null;
            }
            finally
            {
                // 释放未成功转移的临时资源
                flippedImage?.Dispose();
                flippedMask?.Dispose();
            }
        }
    }
}
