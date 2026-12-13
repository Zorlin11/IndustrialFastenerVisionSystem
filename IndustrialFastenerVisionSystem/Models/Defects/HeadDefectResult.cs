
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Models.Defects
{
    /// <summary>
    /// 头部划痕检测结果模型。
    /// 用于保存缺陷判定信息、定位结果及检测过程中的中间图像。
    /// </summary>
    public class HeadDefectResult : IDisposable
    {
        // ==================== 缺陷判定结果 ====================

        /// <summary>
        /// 头部是否检测到划痕缺陷。
        /// </summary>
        public bool HasDefect { get; set; }

        /// <summary>
        /// 检测到的划痕缺陷数量。
        /// </summary>
        public int DefectCount { get; set; }


        // ==================== 缺陷定位结果 ====================

        /// <summary>
        /// 头部划痕缺陷区域的定位矩形集合。
        /// </summary>
        public List<Rect> DefectRects { get; set; } = new();


        // ==================== 检测中间图像 ====================

        /// <summary>
        /// 头部残差分析图像。
        /// </summary>
        public Mat? ResidualImage { get; set; }

        /// <summary>
        /// 头部划痕候选区域二值掩膜。
        /// </summary>
        public Mat? CandidateMask { get; set; }

        /// <summary>
        /// 头部灰度图像。
        /// </summary>
        public Mat? HeadGray { get; set; }


        // ==================== 头部 ROI 坐标信息 ====================

        /// <summary>
        /// 头部 ROI 左上角在原图中的 X 坐标。
        /// </summary>
        public int HeadOriginX { get; set; }

        /// <summary>
        /// 头部 ROI 左上角在原图中的 Y 坐标。
        /// </summary>
        public int HeadOriginY { get; set; }


        // ==================== 资源释放 ====================

        /// <summary>
        /// 释放头部划痕检测过程中持有的图像资源。
        /// </summary>
        public void Dispose()
        {
            ResidualImage?.Dispose();
            ResidualImage = null;

            CandidateMask?.Dispose();
            CandidateMask = null;

            HeadGray?.Dispose();
            HeadGray = null;
        }
    }
}
