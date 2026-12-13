
namespace IndustrialFastenerVisionSystem.Models.Defects
{
    /// <summary>
    /// 过度耦合检测结果模型。
    /// 用于保存过度耦合检测状态及相关宽度特征。
    /// </summary>
    public class OverCouplingDetectionResult
    {
        // ==================== 检测状态 ====================

        /// <summary>
        /// 检测过程是否成功。
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 工件是否存在过度耦合缺陷。
        /// </summary>
        public bool IsOverCoupling { get; set; }


        // ==================== 宽度特征 ====================

        /// <summary>
        /// 螺杆参考宽度。
        /// </summary>
        public double ShaftWidth { get; set; }

        /// <summary>
        /// 工件顶部检测区域的宽度。
        /// </summary>
        public double TopWidth { get; set; }

        /// <summary>
        /// 工件底部检测区域的宽度。
        /// </summary>
        public double BottomWidth { get; set; }

        /// <summary>
        /// 顶部宽度与螺杆参考宽度的比值。
        /// </summary>
        public double TopRatio { get; set; }

        /// <summary>
        /// 底部宽度与螺杆参考宽度的比值。
        /// </summary>
        public double BottomRatio { get; set; }


        // ==================== 检测信息 ====================

        /// <summary>
        /// 检测结果说明或失败原因。
        /// </summary>
        public string Message { get; set; } = string.Empty;


        // ==================== 结果创建方法 ====================

        /// <summary>
        /// 创建检测失败结果。
        /// </summary>
        /// <param name="message">检测失败原因。</param>
        /// <returns>检测失败的结果对象。</returns>
        public static OverCouplingDetectionResult Failed(string message)
        {
            return new OverCouplingDetectionResult
            {
                Success = false,
                Message = message
            };
        }
    }
}
