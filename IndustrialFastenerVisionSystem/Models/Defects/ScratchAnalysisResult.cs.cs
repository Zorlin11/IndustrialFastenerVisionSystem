
using OpenCvSharp;

namespace IndustrialFastenerVisionSystem.Models.Defects
{
    /// <summary>
    /// 划痕特征分析结果模型。
    /// 用于保存图像预处理结果、候选区域掩膜及区域特征数据。
    /// 同时负责释放分析过程中创建的图像资源。
    /// </summary>
    public class ScratchAnalysisResult : IDisposable
    {
        // ==================== 图像基本信息 ====================

        /// <summary>
        /// 当前分析图像的文件名称。
        /// </summary>
        public string ImageName { get; set; } = string.Empty;


        // ==================== 图像预处理结果 ====================

        /// <summary>
        /// 输入图像的灰度图。
        /// </summary>
        public Mat? Gray { get; set; }

        /// <summary>
        /// 高斯背景图像。
        /// </summary>
        public Mat? Background { get; set; }

        /// <summary>
        /// 原始图像与背景图像之间的亮度残差图。
        /// </summary>
        public Mat? Residual { get; set; }


        // ==================== 候选区域检测结果 ====================

        /// <summary>
        /// 划痕候选区域二值掩膜。
        /// </summary>
        public Mat? CandidateMask { get; set; }


        // ==================== 局部纹理特征 ====================

        /// <summary>
        /// 图像局部标准差数据。
        /// </summary>
        public Mat? LocalStdDev { get; set; }

        /// <summary>
        /// 局部标准差可视化图像。
        /// </summary>
        public Mat? StdDevDisplay { get; set; }

        /// <summary>
        /// Sobel 算子计算得到的梯度图像。
        /// </summary>
        public Mat? SobelGradient { get; set; }


        // ==================== 区域特征数据 ====================

        /// <summary>
        /// 划痕候选区域的特征数据集合。
        /// </summary>
        public List<RegionFeature> Features { get; set; } = new();


        // ==================== 资源释放 ====================

        /// <summary>
        /// 释放划痕分析过程中持有的图像资源。
        /// </summary>
        public void Dispose()
        {
            Gray?.Dispose();
            Background?.Dispose();
            Residual?.Dispose();
            CandidateMask?.Dispose();
            LocalStdDev?.Dispose();
            StdDevDisplay?.Dispose();
            SobelGradient?.Dispose();
        }
    }
}
