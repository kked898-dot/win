using CourseScanPro.Core.Enums;

namespace CourseScanPro.Core.Models
{
    /// <summary>
    /// 扫描资料实体类
    /// </summary>
    public class ScanDocument
    {
        /// <summary>
        /// 资料ID
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 课程名称
        /// </summary>
        public string CourseName { get; set; } = string.Empty;

        /// <summary>
        /// 资料标题
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 标签（多个标签用逗号分隔）
        /// </summary>
        public string Tags { get; set; } = string.Empty;

        /// <summary>
        /// 备注
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// 原图路径
        /// </summary>
        public string OriginalImagePath { get; set; } = string.Empty;

        /// <summary>
        /// 处理后图片路径
        /// </summary>
        public string ProcessedImagePath { get; set; } = string.Empty;

        /// <summary>
        /// 处理方式
        /// </summary>
        public ProcessMode ProcessMode { get; set; } = ProcessMode.Original;

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
