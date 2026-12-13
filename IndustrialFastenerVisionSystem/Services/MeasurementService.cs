using IndustrialFastenerVisionSystem.Models;
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Services
{
    /// <summary>
    /// 工件尺寸测量服务。
    /// 负责识别头部与螺杆的分界位置，并计算工件的主要几何尺寸。
    /// </summary>
    public class MeasurementService
    {
        // ==================== 成员字段 ====================

        private readonly WidthAnalysisService _widthService =
            new WidthAnalysisService();


        // ==================== 尺寸测量 ====================

        /// <summary>
        /// 根据二值掩膜和中心轴检测结果计算工件尺寸。
        /// </summary>
        /// <param name="mask">工件二值掩膜。</param>
        /// <param name="centerAxisResult">中心轴检测结果。</param>
        /// <returns>尺寸测量结果，测量失败时返回 null。</returns>
        public DimensionResult? Measure(
            Mat mask,
            CenterAxisResult centerAxisResult)
        {
            // 1. 输入检查
            if (mask == null || mask.Empty())
                return null;

            if (centerAxisResult == null ||
                centerAxisResult.EstimatedShaftWidth <= 0)
            {
                return null;
            }

            // 2. 获取逐行宽度信息
            var profile = _widthService.GetWidthProfile(mask);

            if (profile == null || profile.RowWidths.Count == 0)
                return null;

            var rowWidths = profile.RowWidths;
            var boundingRect = profile.BoundingRect;

            int profileHeight = rowWidths.Count;

            if (profileHeight != boundingRect.Height)
                return null;

            // 3. 寻找头部与螺杆的分界位置
            double shaftWidthPx = centerAxisResult.EstimatedShaftWidth;

            int headEndIndex = FindHeadShaftBoundary(
                profile,
                shaftWidthPx);

            // 台阶检测失败时，使用中心轴稳定区域起点作为备用位置
            if (headEndIndex == -1)
            {
                int fallbackY = centerAxisResult.StartPoint.Y;
                int fallbackIndex = fallbackY - boundingRect.Top;

                if (fallbackIndex <= 0 || fallbackIndex >= profileHeight)
                    return null;

                headEndIndex = fallbackIndex;

                System.Diagnostics.Debug.WriteLine(
                    "警告：台阶分界检测失败，使用中心轴稳定区域起点作为备用位置。");
            }

            // 检查最终分界索引
            if (headEndIndex <= 0 || headEndIndex >= profileHeight)
                return null;

            // 转换为图像中的实际 Y 坐标
            int headEndY = boundingRect.Top + headEndIndex;

            // 4. 计算头部最大宽度
            double headWidthPx = 0;

            for (int i = 0; i < headEndIndex; i++)
            {
                if (rowWidths[i] > headWidthPx)
                    headWidthPx = rowWidths[i];
            }

            // 5. 计算各项尺寸
            double totalLengthPx = boundingRect.Height;

            // 螺杆宽度直接复用中心轴检测结果
            double measuredShaftWidthPx = shaftWidthPx;

            // 螺杆长度：从头杆分界位置到工件底部
            double shaftLengthPx = profileHeight - headEndIndex;

            // 6. 计算尺寸标注位置
            int headWidthY = boundingRect.Top + headEndIndex / 2;

            int shaftWidthY = headEndY +
                (boundingRect.Bottom - headEndY) / 2;

            // 7. 返回测量结果
            return new DimensionResult
            {
                TotalLengthPx = totalLengthPx,
                HeadWidthPx = headWidthPx,
                ShaftWidthPx = measuredShaftWidthPx,
                ShaftLengthPx = shaftLengthPx,

                HeadWidthY = headWidthY,
                ShaftWidthY = shaftWidthY,

                HeadEndY = headEndY,
                BoundaryIndex = headEndIndex,

                BoundingLeft = boundingRect.Left,
                BoundingRight = boundingRect.Right,
                BoundingTop = boundingRect.Top,
                BoundingBottom = boundingRect.Bottom
            };
        }


        // ==================== 头杆分界检测 ====================

        /// <summary>
        /// 根据宽度突变和后续螺杆稳定性，寻找头部与螺杆的分界位置。
        /// 返回值为 RowWidths 的局部索引，检测失败时返回 -1。
        /// </summary>
        /// <param name="profile">工件逐行宽度信息。</param>
        /// <param name="estimatedShaftWidth">估算的螺杆宽度。</param>
        private int FindHeadShaftBoundary(
            WidthProfile profile,
            double estimatedShaftWidth)
        {
            var widths = profile.RowWidths;

            if (widths == null || widths.Count < 20)
                return -1;

            if (estimatedShaftWidth <= 0)
                return -1;

            // 1. 设置搜索参数
            const int windowSize = 3;

            int searchStart = windowSize;
            int searchEnd = (int)(widths.Count * 0.8);

            double maxDrop = 0;
            int boundaryIndex = -1;

            // 2. 从上向下搜索明显的宽度突变
            for (int i = searchStart; i < searchEnd; i++)
            {
                // 计算突变前的平均宽度
                double beforeAverage = 0;

                for (int j = i - windowSize; j < i; j++)
                {
                    beforeAverage += widths[j];
                }

                beforeAverage /= windowSize;

                // 计算突变后的平均宽度
                double afterAverage = 0;

                for (int j = i; j < i + windowSize; j++)
                {
                    afterAverage += widths[j];
                }

                afterAverage /= windowSize;

                // 3. 判断突变前是否属于较宽的头部区域
                if (beforeAverage < estimatedShaftWidth * 1.7)
                    continue;

                // 4. 判断突变后是否已经明显接近螺杆区域
                if (afterAverage > estimatedShaftWidth * 1.6)
                    continue;

                // 5. 计算前后窗口的宽度下降量
                double widthDrop = beforeAverage - afterAverage;

                double minDrop = Math.Max(
                    20,
                    estimatedShaftWidth * 0.25);

                if (widthDrop < minDrop)
                    continue;

                // 6. 保留下降幅度最大的候选位置
                if (widthDrop > maxDrop)
                {
                    maxDrop = widthDrop;
                    boundaryIndex = i;
                }
            }

            if (boundaryIndex == -1)
                return -1;

            // 7. 验证候选位置下方是否存在稳定的螺杆区域
            int validShaftRows = 0;
            int nonEmptyRows = 0;

            for (int i = boundaryIndex; i < widths.Count; i++)
            {
                int width = widths[i];

                if (width <= 0)
                    continue;

                nonEmptyRows++;

                if (width >= estimatedShaftWidth * 0.75 &&
                    width <= estimatedShaftWidth * 1.25)
                {
                    validShaftRows++;
                }
            }

            // 至少需要 20 行有效螺杆区域
            if (validShaftRows < 20 || nonEmptyRows == 0)
                return -1;

            // 稳定螺杆行占比至少达到 60%
            double stableRatio =
                (double)validShaftRows / nonEmptyRows;

            if (stableRatio < 0.6)
                return -1;

            // 输出分界检测结果
            System.Diagnostics.Debug.WriteLine(
                $"头杆分界检测成功：局部索引={boundaryIndex}, " +
                $"实际Y={profile.BoundingRect.Top + boundaryIndex}, " +
                $"宽度下降={maxDrop:F1}, " +
                $"螺杆稳定比例={stableRatio:P1}");

            return boundaryIndex;
        }
    }
}
