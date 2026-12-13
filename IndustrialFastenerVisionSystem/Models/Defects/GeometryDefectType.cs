
namespace IndustrialFastenerVisionSystem.Models.Defects
{
    /// <summary>
    /// 工件几何缺陷分类枚举。
    /// 用于表示工件几何检测的最终判定结果。
    /// </summary>
    public enum GeometryDefectType
    {
        /// <summary>
        /// 未知状态，无法完成检测结果判定。
        /// </summary>
        Unknown,

        /// <summary>
        /// 工件正常，未发现几何缺陷。
        /// </summary>
        Normal,

        /// <summary>
        /// 缺少螺栓头。
        /// </summary>
        Lacking,

        /// <summary>
        /// 工件存在过度耦合缺陷。
        /// </summary>
        OverCoupling,

        /// <summary>
        /// 多个几何缺陷检测结果发生冲突。
        /// </summary>
        Conflict,

        /// <summary>
        /// 检测到划痕缺陷。
        /// </summary>
        Scratch
    }
}
