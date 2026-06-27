namespace CourseScanPro.Core.Enums
{
    /// <summary>
    /// 图像处理模式枚举
    /// </summary>
    public enum ProcessMode
    {
        /// <summary>
        /// 原图
        /// </summary>
        Original = 0,

        /// <summary>
        /// 灰度化
        /// </summary>
        Grayscale = 1,

        /// <summary>
        /// 二值化
        /// </summary>
        Binary = 2,

        /// <summary>
        /// 锐化
        /// </summary>
        Sharpen = 3,

        /// <summary>
        /// 去噪
        /// </summary>
        Denoise = 4,

        /// <summary>
        /// 对比度增强
        /// </summary>
        ContrastEnhance = 5,

        /// <summary>
        /// 左旋转90度
        /// </summary>
        RotateLeft = 6,

        /// <summary>
        /// 右旋转90度
        /// </summary>
        RotateRight = 7,

        /// <summary>
        /// 扫描增强（综合处理，适合文档图片）
        /// </summary>
        ScanEnhance = 8
    }
}
