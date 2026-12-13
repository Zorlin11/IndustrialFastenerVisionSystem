
using IndustrialFastenerVisionSystem.Models;
using OpenCvSharp;
using Point = OpenCvSharp.Point;

namespace IndustrialFastenerVisionSystem.Services
{
    public class CenterAxisService
    {
        private readonly WidthAnalysisService _widthService = new WidthAnalysisService();

        // ==================== 中心轴检测 ====================

        /// <summary>
        /// 根据工件掩膜提取中心轴采样点，并通过最小二乘法拟合中心轴。
        /// </summary>
        public CenterAxisResult? DetectCenterAxis(Mat rotatedMask)
        {
            // 1. 输入检查
            if (rotatedMask == null || rotatedMask.Empty())
                return null;

            // 2. 获取逐行宽度分析结果
            var profile = _widthService.GetWidthProfile(rotatedMask);

            if (profile == null || profile.RowWidths.Count == 0)
                return null;

            var rowWidths = profile.RowWidths;
            var rowCenters = profile.RowCenters;

            // 3. 统计宽度直方图，估算螺杆宽度
            Dictionary<int, int> histogram = new Dictionary<int, int>();

            for (int i = 0; i < rowWidths.Count; i++)
            {
                int width = rowWidths[i];

                // 跳过没有工件的空行
                if (width <= 0)
                    continue;

                // 按照 5 像素为一个区间进行分箱
                int bin = width / 5;

                if (histogram.ContainsKey(bin))
                    histogram[bin]++;
                else
                    histogram[bin] = 1;
            }

            if (histogram.Count == 0)
                return null;

            // 获取出现次数最多的宽度区间
            int dominantBin = histogram
                .OrderByDescending(item => item.Value)
                .First()
                .Key;

            // 估算螺杆宽度
            double estimatedShaftWidth = dominantBin * 5 + 2.5;

            // 4. 筛选符合螺杆宽度范围的行
            double minWidth = estimatedShaftWidth * 0.75;
            double maxWidth = estimatedShaftWidth * 1.25;

            bool[] validRows = new bool[rowWidths.Count];

            for (int i = 0; i < rowWidths.Count; i++)
            {
                validRows[i] =
                    rowWidths[i] >= minWidth &&
                    rowWidths[i] <= maxWidth;
            }

            // 5. 寻找最长连续有效区域
            int bestStart = -1;
            int bestEnd = -1;
            int bestLength = 0;

            int currentStart = -1;

            for (int i = 0; i < validRows.Length; i++)
            {
                if (validRows[i])
                {
                    // 记录当前连续区域的起点
                    if (currentStart == -1)
                        currentStart = i;
                }
                else
                {
                    // 当前区域结束，计算连续长度
                    if (currentStart != -1)
                    {
                        int currentLength = i - currentStart;

                        if (currentLength > bestLength)
                        {
                            bestLength = currentLength;
                            bestStart = currentStart;
                            bestEnd = i - 1;
                        }

                        currentStart = -1;
                    }
                }
            }

            // 处理遍历结束时仍未结束的连续区域
            if (currentStart != -1)
            {
                int currentLength = validRows.Length - currentStart;

                if (currentLength > bestLength)
                {
                    bestLength = currentLength;
                    bestStart = currentStart;
                    bestEnd = validRows.Length - 1;
                }
            }

            // 连续有效区域过短时，不进行中心轴拟合
            if (bestStart < 0 || bestEnd - bestStart < 10)
                return null;

            // 6. 提取中心轴采样点
            List<Point> samplePoints = new List<Point>();

            for (int i = bestStart; i <= bestEnd; i++)
            {
                if (rowCenters[i] < 0)
                    continue;

                samplePoints.Add(
                    new Point(
                        (int)Math.Round(rowCenters[i]),
                        profile.BoundingRect.Top + i
                    )
                );
            }

            if (samplePoints.Count < 10)
                return null;

            // 7. 最小二乘法拟合中心轴
            // 计算采样点的平均坐标
            double meanX = samplePoints.Average(point => point.X);
            double meanY = samplePoints.Average(point => point.Y);

            double numerator = 0;
            double denominator = 0;

            foreach (var point in samplePoints)
            {
                double diffX = point.X - meanX;
                double diffY = point.Y - meanY;

                numerator += diffX * diffY;
                denominator += diffY * diffY;
            }

            // 避免分母过小导致计算异常
            if (Math.Abs(denominator) < 1e-9)
                return null;

            // 拟合直线方程：X = slope * Y + intercept
            double slope = numerator / denominator;
            double intercept = meanX - slope * meanY;

            // 计算平均绝对拟合误差
            double errorSum = samplePoints.Sum(point =>
                Math.Abs(point.X - (slope * point.Y + intercept)));

            // 8. 生成中心轴检测结果
            Point firstPoint = samplePoints.First();
            Point lastPoint = samplePoints.Last();

            return new CenterAxisResult
            {
                Slope = slope,
                Intercept = intercept,

                // 中心轴倾斜角度
                Angle = Math.Atan(slope) * 180.0 / Math.PI,

                // 平均绝对拟合误差
                MeanError = errorSum / samplePoints.Count,

                // 采样信息
                SampleCount = samplePoints.Count,
                SamplePoints = samplePoints,

                // 螺杆宽度估算值
                EstimatedShaftWidth = estimatedShaftWidth,

                // 中心轴起点
                StartPoint = new Point(
                    (int)Math.Round(slope * firstPoint.Y + intercept),
                    firstPoint.Y
                ),

                // 中心轴终点
                EndPoint = new Point(
                    (int)Math.Round(slope * lastPoint.Y + intercept),
                    lastPoint.Y
                )
            };
        }
    }
}
