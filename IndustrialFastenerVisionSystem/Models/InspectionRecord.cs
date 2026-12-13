
namespace IndustrialFastenerVisionSystem.Models
{
    /// <summary>
    /// 历史检测记录数据模型。
    /// 用于保存单次检测的基本信息、检测结果及尺寸测量数据。
    /// </summary>
    public class InspectionRecord
    {
        // ==================== 记录基本信息 ====================

        /// <summary>
        /// 数据库主键 ID。
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 原始检测图片名称。
        /// </summary>
        public string ImageName { get; set; } = string.Empty;

        /// <summary>
        /// 原始检测图片的存储路径。
        /// </summary>
        public string ImagePath { get; set; } = string.Empty;

        /// <summary>
        /// 检测完成时间。
        /// </summary>
        public DateTime InspectionTime { get; set; }


        // ==================== 检测结果 ====================

        /// <summary>
        /// 最终几何缺陷分类。
        /// </summary>
        public string GeometryDefectType { get; set; } = string.Empty;

        /// <summary>
        /// 中心轴倾斜角度，单位：度。
        /// </summary>
        public double CenterAxisAngle { get; set; }

        /// <summary>
        /// 是否缺少螺栓头。
        /// </summary>
        public bool IsLacking { get; set; }

        /// <summary>
        /// 是否存在过度耦合。
        /// </summary>
        public bool IsOverCoupling { get; set; }


        // ==================== 尺寸测量结果 ====================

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

        /// <summary>
        /// 头部尺寸测量结果是否有效。
        /// </summary>
        public bool HasValidHeadMeasurement { get; set; }
    }
}
