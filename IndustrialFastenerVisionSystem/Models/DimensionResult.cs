
namespace IndustrialFastenerVisionSystem.Models
{
    /// <summary>
    /// 工件尺寸测量结果模型。
    /// 用于保存紧固件整体尺寸、头杆分界位置及图像边界信息。
    /// </summary>
    public class DimensionResult
    {
        // ==================== 基本尺寸信息 ====================

        /// <summary>
        /// 工件总长度，单位：像素。
        /// </summary>
        public double TotalLengthPx { get; set; }

        /// <summary>
        /// 螺栓头部宽度，单位：像素。
        /// </summary>
        public double HeadWidthPx { get; set; }

        /// <summary>
        /// 螺杆主体宽度，单位：像素。
        /// </summary>
        public double ShaftWidthPx { get; set; }

        /// <summary>
        /// 螺杆主体长度，单位：像素。
        /// </summary>
        public double ShaftLengthPx { get; set; }


        // ==================== 头杆分界信息 ====================

        /// <summary>
        /// 头部结束位置对应的图像 Y 坐标。
        /// </summary>
        public int HeadEndY { get; set; }

        /// <summary>
        /// 头杆分界点在宽度数组中的局部索引。
        /// </summary>
        public int BoundaryIndex { get; set; }

        /// <summary>
        /// 头部宽度测量位置对应的 Y 坐标。
        /// </summary>
        public int HeadWidthY { get; set; }

        /// <summary>
        /// 螺杆宽度测量位置对应的 Y 坐标。
        /// </summary>
        public int ShaftWidthY { get; set; }


        // ==================== 测量有效性 ====================

        /// <summary>
        /// 是否存在有效的螺栓头尺寸测量结果。
        /// 默认值为 true。
        /// </summary>
        public bool HasValidHeadMeasurement { get; set; } = true;


        // ==================== 工件外接边界 ====================

        /// <summary>
        /// 工件外接矩形的顶部 Y 坐标。
        /// </summary>
        public int BoundingTop { get; set; }

        /// <summary>
        /// 工件外接矩形的底部 Y 坐标。
        /// </summary>
        public int BoundingBottom { get; set; }

        /// <summary>
        /// 工件外接矩形的左侧 X 坐标。
        /// </summary>
        public int BoundingLeft { get; set; }

        /// <summary>
        /// 工件外接矩形的右侧 X 坐标。
        /// </summary>
        public int BoundingRight { get; set; }
    }
}
