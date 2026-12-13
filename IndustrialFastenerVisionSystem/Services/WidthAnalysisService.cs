
using IndustrialFastenerVisionSystem.Models;
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Services
{
    /// <summary>
    /// 宽度分析服务。
    /// 通过逐行扫描工件掩膜，获取每一行的宽度和中心位置。
    /// </summary>
    public class WidthAnalysisService
    {
        // ==================== 逐行宽度分析 ====================

        /// <summary>
        /// 获取工件的逐行宽度信息。
        /// 首先提取最大外部轮廓并生成纯净掩膜，
        /// 然后逐行计算工件宽度和中心位置。
        /// </summary>
        /// <param name="mask">输入的二值掩膜。</param>
        /// <returns>逐行宽度分析结果，分析失败时返回 null。</returns>
        public WidthProfile? GetWidthProfile(Mat mask)
        {
            // 1. 输入检查
            if (mask == null || mask.Empty())
                return null;

            // 2. 提取外部轮廓
            using Mat input = mask.Clone();

            Cv2.FindContours(
                input,
                out OpenCvSharp.Point[][] contours,
                out _,
                RetrievalModes.External,
                ContourApproximationModes.ApproxSimple);

            if (contours.Length == 0)
                return null;

            // 3. 获取面积最大的轮廓
            OpenCvSharp.Point[] maxContour = contours
                .OrderByDescending(contour => Cv2.ContourArea(contour))
                .First();

            Rect boundingRect = Cv2.BoundingRect(maxContour);

            // 4. 根据最大轮廓生成纯净掩膜
            using Mat objectMask = Mat.Zeros(
                mask.Size(),
                MatType.CV_8UC1);

            Cv2.DrawContours(
                objectMask,
                new[] { maxContour },
                -1,
                Scalar.White,
                -1);

            // 5. 初始化宽度分析结果
            var profile = new WidthProfile
            {
                BoundingRect = boundingRect
            };

            // 6. 逐行扫描，计算宽度和中心位置
            for (int y = boundingRect.Top; y < boundingRect.Bottom; y++)
            {
                int minX = boundingRect.Right;
                int maxX = boundingRect.Left;

                for (int x = boundingRect.Left; x < boundingRect.Right; x++)
                {
                    if (objectMask.At<byte>(y, x) > 0)
                    {
                        minX = Math.Min(minX, x);
                        maxX = Math.Max(maxX, x);
                    }
                }

                // 当前行没有有效前景像素
                if (maxX < minX)
                {
                    profile.RowWidths.Add(0);
                    profile.RowCenters.Add(-1);
                }
                else
                {
                    // 记录当前行宽度
                    profile.RowWidths.Add(maxX - minX + 1);

                    // 记录当前行中心位置
                    profile.RowCenters.Add((minX + maxX) / 2.0);
                }
            }

            return profile;
        }
    }
}
