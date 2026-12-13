
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Models
{
    /// <summary>
    /// 工件宽度分析结果模型。
    /// 用于保存工件轮廓范围及逐行宽度、中心位置数据。
    /// </summary>
    public class WidthProfile
    {
        // ==================== 工件轮廓范围 ====================

        /// <summary>
        /// 工件轮廓的外接矩形。
        /// </summary>
        public Rect BoundingRect { get; set; }


        // ==================== 逐行宽度数据 ====================

        /// <summary>
        /// 工件每一行对应的宽度数据。
        /// 数组索引对应工件外接矩形内的相对 Y 坐标。
        /// </summary>
        public List<int> RowWidths { get; set; } = new();


        // ==================== 逐行中心位置数据 ====================

        /// <summary>
        /// 工件每一行对应的水平中心位置。
        /// 数组索引与 RowWidths 保持一致。
        /// </summary>
        public List<double> RowCenters { get; set; } = new();
    }
}
