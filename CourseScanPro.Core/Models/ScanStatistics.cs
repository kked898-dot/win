namespace CourseScanPro.Core.Models
{
    /// <summary>
    /// 扫描资料统计数据模型
    /// </summary>
    public class ScanStatistics
    {
        /// <summary>
        /// 资料总数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 今日新增数量
        /// </summary>
        public int TodayCount { get; set; }

        /// <summary>
        /// 当前筛选结果数量
        /// </summary>
        public int FilteredCount { get; set; }
    }
}
