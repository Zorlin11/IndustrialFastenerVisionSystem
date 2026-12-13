
namespace IndustrialFastenerVisionSystem.Models
{
    /// <summary>
    /// 单个候选缺陷区域的特征数据模型。
    /// 用于记录区域几何信息、图像特征及背景对比特征。
    /// </summary>
    public class RegionFeature
    {
        // ==================== 图像信息 ====================

        /// <summary>
        /// 所属图像的文件名称。
        /// </summary>
        public string ImageName { get; set; } = string.Empty;


        // ==================== 区域基本信息 ====================

        /// <summary>
        /// 候选区域编号。
        /// </summary>
        public int RegionId { get; set; }


        // ==================== 几何特征 ====================

        /// <summary>
        /// 区域面积。
        /// </summary>
        public int Area { get; set; }

        /// <summary>
        /// 区域左上角 X 坐标。
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// 区域左上角 Y 坐标。
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// 区域宽度。
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 区域高度。
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 区域宽高比。
        /// </summary>
        public double AspectRatio { get; set; }


        // ==================== 归一化位置特征 ====================

        /// <summary>
        /// 区域归一化 Y 坐标。
        /// </summary>
        public double RelativeY { get; set; }


        // ==================== 图像特征 ====================

        /// <summary>
        /// 区域平均残差值。
        /// </summary>
        public double MeanResidual { get; set; }

        /// <summary>
        /// 区域平均标准差。
        /// </summary>
        public double MeanStdDev { get; set; }

        /// <summary>
        /// 区域平均梯度值。
        /// </summary>
        public double MeanGradient { get; set; }


        // ==================== 背景对比特征 ====================

        /// <summary>
        /// 区域背景残差值。
        /// </summary>
        public double BackgroundResidual { get; set; }

        /// <summary>
        /// 区域残差与背景之间的差值。
        /// </summary>
        public double ResidualDifference { get; set; }
    }
}
