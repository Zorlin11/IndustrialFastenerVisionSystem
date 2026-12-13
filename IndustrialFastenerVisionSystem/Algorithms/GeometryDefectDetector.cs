
using IndustrialFastenerVisionSystem.Models.Defects;
using IndustrialFastenerVisionSystem.Services;
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Algorithms
{
    /// <summary>
    /// 几何缺陷检测器。
    /// 负责根据工件轮廓宽度特征检测几何结构异常。
    /// </summary>
    public class GeometryDefectDetector
    {
        // ==================== 服务依赖 ====================

        private readonly WidthAnalysisService _widthService;


        // ==================== 构造函数 ====================

        /// <summary>
        /// 初始化几何缺陷检测器。
        /// </summary>
        public GeometryDefectDetector()
        {
            _widthService = new WidthAnalysisService();
        }


        // ==================== 缺少螺栓头检测 ====================

        /// <summary>
        /// 根据工件最大宽度与主体宽度的比例，
        /// 判断是否存在缺少螺栓头缺陷。
        /// </summary>
        /// <param name="mask">工件二值掩膜。</param>
        /// <returns>缺少螺栓头检测结果。</returns>
        public LackingDetectionResult DetectLacking(Mat mask)
        {
            if (mask == null || mask.Empty())
                return LackingDetectionResult.Failed("输入图像为空");

            // 提取工件逐行宽度数据
            var profile = _widthService.GetWidthProfile(mask);

            if (profile == null || profile.RowWidths == null)
                return LackingDetectionResult.Failed("无法提取工件宽度曲线");

            // 提取有效宽度数据
            var validWidths = profile.RowWidths
                .Where(w => w > 0)
                .ToArray();

            if (validWidths.Length < 20)
                return LackingDetectionResult.Failed("有效轮廓数据不足");

            // 计算最大宽度与主体中位宽度
            double maxWidth = validWidths.Max();
            double shaftWidth = CalculateMedian(validWidths);

            if (shaftWidth <= 0)
                return LackingDetectionResult.Failed("主体宽度计算失败");

            // 计算宽度比例
            double widthRatio = maxWidth / shaftWidth;

            // 初始判断阈值，后续通过多组样本验证
            const double lackingThreshold = 1.25;

            bool isLacking = widthRatio < lackingThreshold;

            return new LackingDetectionResult
            {
                Success = true,
                IsLacking = isLacking,
                MaxWidth = maxWidth,
                ShaftWidth = shaftWidth,
                WidthRatio = widthRatio,
                Message = isLacking
                    ? "疑似缺少螺栓头"
                    : "未发现明显缺少螺栓头特征"
            };
        }


        // ==================== 过度耦合检测 ====================

        /// <summary>
        /// 根据工件顶部、底部与中间螺杆主体的宽度关系，
        /// 判断是否存在过度耦合缺陷。
        /// </summary>
        /// <param name="mask">工件二值掩膜。</param>
        /// <returns>过度耦合检测结果。</returns>
        public OverCouplingDetectionResult DetectOverCoupling(Mat mask)
        {
            if (mask == null || mask.Empty())
                return OverCouplingDetectionResult.Failed("输入图像为空");

            // 提取工件逐行宽度数据
            var profile = _widthService.GetWidthProfile(mask);

            if (profile == null || profile.RowWidths == null)
                return OverCouplingDetectionResult.Failed("无法提取宽度曲线");

            var widths = profile.RowWidths;

            int height = widths.Count;

            if (height < 50)
                return OverCouplingDetectionResult.Failed("轮廓数据不足");

            // 1. 计算三个分析区域的位置

            // 顶部区域：5% ~ 20%
            int topStart = (int)(height * 0.05);
            int topEnd = (int)(height * 0.20);

            // 螺杆主体区域：30% ~ 70%
            int shaftStart = (int)(height * 0.30);
            int shaftEnd = (int)(height * 0.70);

            // 底部区域：80% ~ 95%
            int bottomStart = (int)(height * 0.80);
            int bottomEnd = (int)(height * 0.95);


            // 2. 提取各区域有效宽度

            int[] topWidths = widths
                .Skip(topStart)
                .Take(topEnd - topStart)
                .Where(w => w > 0)
                .ToArray();

            int[] shaftWidths = widths
                .Skip(shaftStart)
                .Take(shaftEnd - shaftStart)
                .Where(w => w > 0)
                .ToArray();

            int[] bottomWidths = widths
                .Skip(bottomStart)
                .Take(bottomEnd - bottomStart)
                .Where(w => w > 0)
                .ToArray();

            if (topWidths.Length < 10 ||
                shaftWidths.Length < 10 ||
                bottomWidths.Length < 10)
            {
                return OverCouplingDetectionResult.Failed(
                    "局部区域有效轮廓数据不足");
            }


            // 3. 使用中位数计算各区域代表宽度

            double topWidth = CalculateMedian(topWidths);
            double shaftWidth = CalculateMedian(shaftWidths);
            double bottomWidth = CalculateMedian(bottomWidths);

            if (shaftWidth <= 0)
                return OverCouplingDetectionResult.Failed(
                    "螺杆主体宽度计算失败");


            // 4. 计算两端与螺杆主体的宽度比例

            double topRatio = topWidth / shaftWidth;
            double bottomRatio = bottomWidth / shaftWidth;


            // 5. 判断顶部和底部是否存在明显宽结构

            // 初始判断阈值，后续通过多样本验证调整
            const double nutWidthRatioThreshold = 1.30;

            bool topHasNut = topRatio >= nutWidthRatioThreshold;
            bool bottomHasNut = bottomRatio >= nutWidthRatioThreshold;


            // 6. 综合判断过度耦合缺陷

            bool isOverCoupling = topHasNut && bottomHasNut;

            return new OverCouplingDetectionResult
            {
                Success = true,
                IsOverCoupling = isOverCoupling,
                ShaftWidth = shaftWidth,
                TopWidth = topWidth,
                BottomWidth = bottomWidth,
                TopRatio = topRatio,
                BottomRatio = bottomRatio,

                Message = isOverCoupling
                    ? "疑似过度耦合"
                    : "未发现明显过度耦合特征"
            };
        }


        // ==================== 通用计算方法 ====================

        /// <summary>
        /// 计算整数数组的中位数。
        /// 如果数据数量为偶数，则取中间两个数的平均值。
        /// </summary>
        /// <param name="values">待计算的数据集合。</param>
        /// <returns>数据中位数。</returns>
        private double CalculateMedian(int[] values)
        {
            // 对数据进行升序排列
            var sorted = values.OrderBy(v => v).ToArray();

            int middle = sorted.Length / 2;

            // 偶数个数据：取中间两个数的平均值
            if (sorted.Length % 2 == 0)
            {
                return (sorted[middle - 1] + sorted[middle]) / 2.0;
            }

            // 奇数个数据：直接取中间值
            return sorted[middle];
        }
    }
}
