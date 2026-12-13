
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Models.Defects
{
    /// <summary>
    /// 单个头部脏污候选区域的数据模型。
    /// 用于保存候选区域的几何特征、灰度信息及定位坐标。
    /// </summary>
    public class HeadContaminationRegion
    {
        // ==================== 区域基本信息 ====================

        /// <summary>
        /// 候选区域编号。
        /// </summary>
        public int RegionId { get; set; }


        // ==================== 区域定位信息 ====================

        /// <summary>
        /// 头部 ROI 坐标系下的局部定位矩形。
        /// </summary>
        public Rect BoundingBox { get; set; }

        /// <summary>
        /// 原始图像坐标系下的定位矩形。
        /// </summary>
        public Rect OriginalBoundingBox { get; set; }


        // ==================== 几何特征 ====================

        /// <summary>
        /// 候选区域面积。
        /// </summary>
        public double Area { get; set; }

        /// <summary>
        /// 候选区域宽度。
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 候选区域高度。
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 候选区域宽高比。
        /// </summary>
        public double AspectRatio { get; set; }


        // ==================== 灰度特征 ====================

        /// <summary>
        /// 候选区域平均灰度值。
        /// </summary>
        public double MeanGray { get; set; }
    }


    /// <summary>
    /// 头部脏污检测结果模型。
    /// 保存候选区域信息及检测过程中生成的图像数据。
    /// </summary>
    public class HeadContaminationResult : IDisposable
    {
        // ==================== 候选区域数据 ====================

        /// <summary>
        /// 检测到的头部脏污候选区域集合。
        /// </summary>
        public List<HeadContaminationRegion> Regions { get; set; }
            = new();


        // ==================== 检测掩膜 ====================

        /// <summary>
        /// 脏污候选区域二值掩膜。
        /// </summary>
        public Mat? CandidateMask { get; set; }

        /// <summary>
        /// 阈值分割结果掩膜。
        /// </summary>
        public Mat? ThresholdMask { get; set; }


        // ==================== 检测可视化结果 ====================

        /// <summary>
        /// 连通域检测可视化图像。
        /// </summary>
        public Mat? ResultImage { get; set; }


        // ==================== 资源释放 ====================

        /// <summary>
        /// 释放检测结果持有的图像资源。
        /// </summary>
        public void Dispose()
        {
            CandidateMask?.Dispose();
            CandidateMask = null;

            ThresholdMask?.Dispose();
            ThresholdMask = null;

            ResultImage?.Dispose();
            ResultImage = null;
        }
    }
}
