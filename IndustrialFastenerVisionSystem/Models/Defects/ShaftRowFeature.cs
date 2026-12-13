
namespace IndustrialFastenerVisionSystem.Models.Defects
{
    /// <summary>
    /// 螺杆单行灰度与纹理特征数据模型。
    /// 用于记录螺杆区域每一行的灰度统计、梯度及有效像素信息。
    /// </summary>
    public class ShaftRowFeature
    {
        // ==================== 行位置信息 ====================

        /// <summary>
        /// 当前行在原始图像中的 Y 坐标。
        /// </summary>
        public int Y { get; set; }


        // ==================== 灰度特征 ====================

        /// <summary>
        /// 当前行有效像素的平均灰度值。
        /// </summary>
        public double Mean { get; set; }

        /// <summary>
        /// 当前行有效像素的灰度标准差。
        /// </summary>
        public double StdDev { get; set; }


        // ==================== 梯度特征 ====================

        /// <summary>
        /// 当前行有效像素的平均梯度值。
        /// </summary>
        public double Gradient { get; set; }


        // ==================== 像素统计信息 ====================

        /// <summary>
        /// 当前行参与统计的有效像素数量。
        /// </summary>
        public int PixelCount { get; set; }
    }
}
