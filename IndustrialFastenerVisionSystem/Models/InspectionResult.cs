
using IndustrialFastenerVisionSystem.Models.Defects;
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Models
{
    /// <summary>
    /// 工件检测结果模型。
    /// 用于统一保存检测状态、图像结果、尺寸测量结果及各类缺陷检测信息。
    /// 同时负责释放检测过程中持有的图像资源。
    /// </summary>
    public class InspectionResult : IDisposable
    {
        // ==================== 检测状态 ====================

        /// <summary>
        /// 本次检测是否成功。
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 检测失败时的错误信息。
        /// </summary>
        public string ErrorMessage { get; set; } = "";


        // ==================== 图像检测结果 ====================

        /// <summary>
        /// 最终检测结果图像。
        /// </summary>
        public Mat? FinalImage { get; set; }

        /// <summary>
        /// 最终检测掩膜图像。
        /// </summary>
        public Mat? FinalMask { get; set; }


        // ==================== 中心轴检测结果 ====================

        /// <summary>
        /// 中心轴检测结果。
        /// </summary>
        public CenterAxisResult? CenterAxis { get; set; }

        // 以下属性暂时保留，用于兼容现有代码。

        /// <summary>
        /// 中心轴倾斜角度。
        /// </summary>
        public double CenterAxisAngle { get; set; }

        /// <summary>
        /// 中心轴拟合平均误差。
        /// </summary>
        public double CenterAxisMeanError { get; set; }

        /// <summary>
        /// 螺杆宽度。
        /// </summary>
        public double ShaftWidth { get; set; }


        // ==================== 尺寸测量结果 ====================

        /// <summary>
        /// 工件整体尺寸测量结果。
        /// </summary>
        public DimensionResult? Dimensions { get; set; }


        // ==================== 几何缺陷检测结果 ====================

        /// <summary>
        /// 缺少螺栓头检测结果。
        /// </summary>
        public LackingDetectionResult? LackingResult { get; set; }

        /// <summary>
        /// 过度耦合检测结果。
        /// </summary>
        public OverCouplingDetectionResult? OverCouplingResult { get; set; }

        /// <summary>
        /// 最终几何缺陷分类。
        /// </summary>
        public GeometryDefectType GeometryDefectType { get; set; }
            = GeometryDefectType.Unknown;


        // ==================== 螺杆表面缺陷检测结果 ====================

        /// <summary>
        /// 螺杆划痕区域。
        /// 保存各划痕在螺杆区域内的起始和结束 Y 坐标。
        /// </summary>
        public List<(int StartY, int EndY)>? ShaftScratchRegions { get; set; }

        /// <summary>
        /// 螺杆脏污区域。
        /// 保存各脏污区域在螺杆区域内的起始和结束 Y 坐标。
        /// </summary>
        public List<(int StartY, int EndY)> ShaftContaminationRegions { get; set; }
            = new();

        /// <summary>
        /// 螺杆脏污定位矩形。
        /// 坐标采用原图坐标系。
        /// </summary>
        public List<Rect> ShaftContaminationRects { get; set; }
            = new();

        /// <summary>
        /// 螺杆划痕二维定位矩形。
        /// 坐标采用原图坐标系。
        /// </summary>
        public List<Rect> ShaftDefectRects { get; set; }
            = new();

        /// <summary>
        /// 螺杆逐行特征分析数据。
        /// </summary>
        public List<ShaftRowFeature>? ShaftProfileData { get; set; }


        // ==================== 头部表面缺陷检测结果 ====================

        /// <summary>
        /// 头部划痕定位矩形。
        /// </summary>
        public List<Rect>? HeadDefectRects { get; set; }

        /// <summary>
        /// 头部脏污检测结果。
        /// </summary>
        public HeadContaminationResult? HeadContaminationResult { get; set; }


        // ==================== 综合表面缺陷判断 ====================

        /// <summary>
        /// 当前工件是否存在表面缺陷。
        /// 根据螺杆划痕、头部划痕及头杆脏污检测结果综合判断。
        /// </summary>
        public bool HasSurfaceDefect =>
            (ShaftScratchRegions?.Count > 0) ||
            (HeadDefectRects?.Count > 0) ||
            (ShaftContaminationRects?.Count > 0) ||
            (HeadContaminationResult?.Regions?.Count > 0);


        // ==================== 宽度分析结果 ====================

        /// <summary>
        /// 整个工件的逐行宽度分析数据。
        /// </summary>
        public WidthProfile? WidthProfile { get; set; }


        // ==================== 资源释放 ====================

        /// <summary>
        /// 释放检测结果持有的图像及相关资源。
        /// </summary>
        public void Dispose()
        {
            FinalImage?.Dispose();
            FinalMask?.Dispose();

            HeadContaminationResult?.Dispose();

            HeadContaminationResult = null;
            FinalImage = null;
            FinalMask = null;
        }
    }
}
