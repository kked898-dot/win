using CourseScanPro.Core.Enums;
using CourseScanPro.Core.Models;

namespace CourseScanPro.Core.Repositories
{
    /// <summary>
    /// 扫描资料仓储接口
    /// </summary>
    public interface IScanDocumentRepository
    {
        /// <summary>
        /// 添加资料记录
        /// </summary>
        int AddDocument(ScanDocument document);

        /// <summary>
        /// 更新资料记录
        /// </summary>
        bool UpdateDocument(ScanDocument document);

        /// <summary>
        /// 删除资料记录
        /// </summary>
        bool DeleteDocument(int documentId);

        /// <summary>
        /// 根据ID获取资料记录
        /// </summary>
        ScanDocument? GetDocumentById(int documentId);

        /// <summary>
        /// 获取所有资料记录
        /// </summary>
        List<ScanDocument> GetAllDocuments();

        /// <summary>
        /// 按课程名称查询
        /// </summary>
        List<ScanDocument> GetDocumentsByCourse(string courseName);

        /// <summary>
        /// 按标签查询
        /// </summary>
        List<ScanDocument> GetDocumentsByTag(string tag);

        /// <summary>
        /// 按处理方式查询
        /// </summary>
        List<ScanDocument> GetDocumentsByProcessMode(ProcessMode processMode);

        /// <summary>
        /// 统计资料数量
        /// </summary>
        ScanStatistics GetStatistics();
    }
}
