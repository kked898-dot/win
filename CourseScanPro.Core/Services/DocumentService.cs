using CourseScanPro.Core.Enums;
using CourseScanPro.Core.Models;
using CourseScanPro.Core.Repositories;

namespace CourseScanPro.Core.Services
{
    /// <summary>
    /// 资料业务逻辑服务类
    /// 封装资料管理的业务规则和数据验证
    /// </summary>
    public class DocumentService
    {
        private readonly IScanDocumentRepository _repository;
        private readonly FileStorageService _storageService;

        /// <summary>
        /// 初始化资料服务
        /// </summary>
        /// <param name="repository">资料仓储</param>
        /// <param name="storageService">文件存储服务</param>
        public DocumentService(IScanDocumentRepository repository, FileStorageService storageService)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        /// <summary>
        /// 保存资料记录
        /// </summary>
        /// <param name="document">资料实体</param>
        /// <param name="processedImagePath">处理后图片路径</param>
        /// <returns>新记录的ID</returns>
        /// <exception cref="ArgumentException">当验证失败时抛出</exception>
        public int SaveDocument(ScanDocument document, string processedImagePath)
        {
            // 验证数据
            ValidateDocument(document);

            // 设置路径
            document.ProcessedImagePath = processedImagePath;
            document.CreatedAt = DateTime.Now;
            document.UpdatedAt = DateTime.Now;

            return _repository.AddDocument(document);
        }

        /// <summary>
        /// 更新资料记录
        /// </summary>
        /// <param name="document">资料实体</param>
        /// <returns>是否更新成功</returns>
        /// <exception cref="ArgumentException">当验证失败时抛出</exception>
        public bool UpdateDocument(ScanDocument document)
        {
            // 验证数据
            ValidateDocument(document);

            document.UpdatedAt = DateTime.Now;
            return _repository.UpdateDocument(document);
        }

        /// <summary>
        /// 删除资料记录
        /// </summary>
        /// <param name="documentId">资料ID</param>
        /// <returns>是否删除成功</returns>
        public bool DeleteDocument(int documentId)
        {
            if (documentId <= 0)
            {
                throw new ArgumentException("资料ID必须大于0", nameof(documentId));
            }

            // 获取记录，删除关联文件
            var document = _repository.GetDocumentById(documentId);
            if (document != null)
            {
                // 删除处理后的图片文件
                if (!string.IsNullOrEmpty(document.ProcessedImagePath))
                {
                    _storageService.DeleteFile(document.ProcessedImagePath);
                }
            }

            return _repository.DeleteDocument(documentId);
        }

        /// <summary>
        /// 获取所有资料记录
        /// </summary>
        public List<ScanDocument> GetAllDocuments()
        {
            return _repository.GetAllDocuments();
        }

        /// <summary>
        /// 根据ID获取资料记录
        /// </summary>
        public ScanDocument? GetDocumentById(int documentId)
        {
            return _repository.GetDocumentById(documentId);
        }

        /// <summary>
        /// 按课程名称查询
        /// </summary>
        public List<ScanDocument> SearchByCourse(string courseName)
        {
            return _repository.GetDocumentsByCourse(courseName);
        }

        /// <summary>
        /// 按标签查询
        /// </summary>
        public List<ScanDocument> SearchByTag(string tag)
        {
            return _repository.GetDocumentsByTag(tag);
        }

        /// <summary>
        /// 按处理方式查询
        /// </summary>
        public List<ScanDocument> SearchByProcessMode(ProcessMode processMode)
        {
            return _repository.GetDocumentsByProcessMode(processMode);
        }

        /// <summary>
        /// 获取统计数据
        /// </summary>
        public ScanStatistics GetStatistics()
        {
            return _repository.GetStatistics();
        }

        /// <summary>
        /// 验证资料数据的有效性
        /// </summary>
        private void ValidateDocument(ScanDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            if (string.IsNullOrWhiteSpace(document.CourseName))
            {
                throw new ArgumentException("课程名称不能为空", nameof(document));
            }

            if (string.IsNullOrWhiteSpace(document.Title))
            {
                throw new ArgumentException("资料标题不能为空", nameof(document));
            }
        }
    }
}
