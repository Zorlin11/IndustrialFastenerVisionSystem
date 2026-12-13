
namespace IndustrialFastenerVisionSystem.Models.Defects
{
    /// <summary>
    /// 缺少螺栓头检测结果模型。
    /// 用于保存缺少螺栓头检测状态及相关宽度特征。
    /// </summary>
    public class LackingDetectionResult
    {
        // ==================== 检测状态 ====================

        /// <summary>
        /// 检测过程是否成功。
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 工件是否存在缺少螺栓头缺陷。
        /// </summary>
        public bool IsLacking { get; set; }


        // ==================== 宽度特征 ====================

        /// <summary>
        /// 检测区域内的最大宽度。
        /// </summary>
        public double MaxWidth { get; set; }

        /// <summary>
        /// 螺杆参考宽度。
        /// </summary>
        public double ShaftWidth { get; set; }

        /// <summary>
        /// 最大宽度与螺杆宽度的比值。
        /// </summary>
        public double WidthRatio { get; set; }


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
        public static LackingDetectionResult Failed(string message)
        {
            return new LackingDetectionResult
            {
                Success = false,
                Message = message
            };
        }
    }
}
