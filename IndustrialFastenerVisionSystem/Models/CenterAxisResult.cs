
namespace IndustrialFastenerVisionSystem.Models
{
    /// <summary>
    /// 中心轴检测结果数据模型。
    /// 用于在算法层、服务层和界面层之间传递中心轴拟合数据。
    /// </summary>
    public class CenterAxisResult
    {
        // ==================== 中心轴拟合参数 ====================

        /// <summary>
        /// 中心轴拟合直线的斜率。
        /// </summary>
        public double Slope { get; set; }

        /// <summary>
        /// 中心轴拟合直线的截距。
        /// </summary>
        public double Intercept { get; set; }

        /// <summary>
        /// 中心轴倾斜角，单位：度。
        /// 由斜率通过反正切计算得到。
        /// </summary>
        public double Angle { get; set; }

        // ==================== 拟合精度信息 ====================

        /// <summary>
        /// 采样点到拟合中心轴直线的平均绝对偏差，单位：像素。
        /// 数值越小，通常表示中心轴拟合效果越好。
        /// </summary>
        public double MeanError { get; set; }

        /// <summary>
        /// 参与中心轴拟合的有效采样点数量。
        /// </summary>
        public int SampleCount { get; set; }

        /// <summary>
        /// 螺杆主体的估算宽度，单位：像素。
        /// </summary>
        public double EstimatedShaftWidth { get; set; }

        // ==================== 中心轴采样数据 ====================

        /// <summary>
        /// 实际参与中心轴拟合的采样点集合。
        /// 每个点包含对应的 X、Y 图像坐标。
        /// </summary>
        public List<OpenCvSharp.Point> SamplePoints { get; set; }
            = new();

        /// <summary>
        /// 拟合中心轴的起点坐标。
        /// </summary>
        public OpenCvSharp.Point StartPoint { get; set; }

        /// <summary>
        /// 拟合中心轴的终点坐标。
        /// </summary>
        public OpenCvSharp.Point EndPoint { get; set; }
    }
}
