using CourseScanPro.Core.Enums;
using CourseScanPro.Core.Models;
using CourseScanPro.Core.Repositories;
using CourseScanPro.Core.Services;
using Xunit;

namespace CourseScanPro.Tests
{
    /// <summary>
    /// 资料服务测试类
    /// </summary>
    public class DocumentServiceTests : IDisposable
    {
        private readonly string _testDbPath;
        private readonly DatabaseContext _dbContext;
        private readonly IScanDocumentRepository _repository;
        private readonly FileStorageService _storageService;
        private readonly DocumentService _service;

        /// <summary>
        /// 初始化测试环境
        /// </summary>
        public DocumentServiceTests()
        {
            // 使用唯一的临时数据库文件名
            _testDbPath = $"test_doc_{Guid.NewGuid()}.db";
            _dbContext = new DatabaseContext(_testDbPath);
            _dbContext.InitializeDatabase();
            _repository = new ScanDocumentRepository(_dbContext);
            _storageService = new FileStorageService(Path.Combine(Path.GetTempPath(), "test_storage"));
            _service = new DocumentService(_repository, _storageService);
        }

        /// <summary>
        /// 清理测试环境
        /// </summary>
        public void Dispose()
        {
            _dbContext.Dispose();

            // 等待一小段时间确保连接完全释放
            Thread.Sleep(50);

            // 尝试删除文件
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    if (File.Exists(_testDbPath))
                    {
                        File.Delete(_testDbPath);
                    }
                    break;
                }
                catch (IOException)
                {
                    Thread.Sleep(100);
                }
            }
        }

        /// <summary>
        /// 测试保存资料 - 成功
        /// </summary>
        [Fact]
        public void SaveDocument_ValidDocument_ShouldReturnId()
        {
            // Arrange
            var document = CreateTestDocument("高数", "第一章笔记");

            // Act
            var id = _service.SaveDocument(document, "/test/path.png");

            // Assert
            Assert.True(id > 0);
        }

        /// <summary>
        /// 测试保存资料 - 课程名称为空
        /// </summary>
        [Fact]
        public void SaveDocument_EmptyCourseName_ShouldThrowArgumentException()
        {
            // Arrange
            var document = CreateTestDocument("", "第一章笔记");

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => _service.SaveDocument(document, "/test/path.png"));
            Assert.Contains("课程名称不能为空", exception.Message);
        }

        /// <summary>
        /// 测试保存资料 - 标题为空
        /// </summary>
        [Fact]
        public void SaveDocument_EmptyTitle_ShouldThrowArgumentException()
        {
            // Arrange
            var document = CreateTestDocument("高数", "");

            // Act & Assert
            var exception = Assert.Throws<ArgumentException>(() => _service.SaveDocument(document, "/test/path.png"));
            Assert.Contains("资料标题不能为空", exception.Message);
        }

        /// <summary>
        /// 测试删除资料
        /// </summary>
        [Fact]
        public void DeleteDocument_ExistingDocument_ShouldReturnTrue()
        {
            // Arrange
            var document = CreateTestDocument("高数", "要删除的笔记");
            var id = _service.SaveDocument(document, "/test/path.png");

            // Act
            var result = _service.DeleteDocument(id);

            // Assert
            Assert.True(result);
            var deletedDoc = _service.GetDocumentById(id);
            Assert.Null(deletedDoc);
        }

        /// <summary>
        /// 测试获取所有资料
        /// </summary>
        [Fact]
        public void GetAllDocuments_ShouldReturnAllDocuments()
        {
            // Arrange
            _service.SaveDocument(CreateTestDocument("高数", "笔记1"), "/test/path1.png");
            _service.SaveDocument(CreateTestDocument("英语", "笔记2"), "/test/path2.png");

            // Act
            var documents = _service.GetAllDocuments();

            // Assert
            Assert.Equal(2, documents.Count);
        }

        /// <summary>
        /// 测试按课程名称查询
        /// </summary>
        [Fact]
        public void SearchByCourse_ShouldReturnMatchingDocuments()
        {
            // Arrange
            _service.SaveDocument(CreateTestDocument("高数", "笔记1"), "/test/path1.png");
            _service.SaveDocument(CreateTestDocument("英语", "笔记2"), "/test/path2.png");

            // Act
            var documents = _service.SearchByCourse("高数");

            // Assert
            Assert.Single(documents);
            Assert.Equal("高数", documents[0].CourseName);
        }

        /// <summary>
        /// 测试按标签查询
        /// </summary>
        [Fact]
        public void SearchByTag_ShouldReturnMatchingDocuments()
        {
            // Arrange
            var doc1 = CreateTestDocument("高数", "笔记1");
            doc1.Tags = "重点,期末";
            _service.SaveDocument(doc1, "/test/path1.png");

            var doc2 = CreateTestDocument("英语", "笔记2");
            doc2.Tags = "听力,期末";
            _service.SaveDocument(doc2, "/test/path2.png");

            // Act
            var documents = _service.SearchByTag("重点");

            // Assert
            Assert.Single(documents);
        }

        /// <summary>
        /// 测试按处理方式查询
        /// </summary>
        [Fact]
        public void SearchByProcessMode_ShouldReturnMatchingDocuments()
        {
            // Arrange
            var doc1 = CreateTestDocument("高数", "笔记1");
            doc1.ProcessMode = ProcessMode.Grayscale;
            _service.SaveDocument(doc1, "/test/path1.png");

            var doc2 = CreateTestDocument("英语", "笔记2");
            doc2.ProcessMode = ProcessMode.Binary;
            _service.SaveDocument(doc2, "/test/path2.png");

            // Act
            var documents = _service.SearchByProcessMode(ProcessMode.Grayscale);

            // Assert
            Assert.Single(documents);
            Assert.Equal(ProcessMode.Grayscale, documents[0].ProcessMode);
        }

        /// <summary>
        /// 测试统计数据
        /// </summary>
        [Fact]
        public void GetStatistics_ShouldReturnCorrectCounts()
        {
            // Arrange
            _service.SaveDocument(CreateTestDocument("高数", "笔记1"), "/test/path1.png");
            _service.SaveDocument(CreateTestDocument("英语", "笔记2"), "/test/path2.png");

            // Act
            var stats = _service.GetStatistics();

            // Assert
            Assert.Equal(2, stats.TotalCount);
            Assert.Equal(2, stats.TodayCount); // 今天创建的
        }

        /// <summary>
        /// 创建测试文档的辅助方法
        /// </summary>
        private ScanDocument CreateTestDocument(string courseName, string title)
        {
            return new ScanDocument
            {
                CourseName = courseName,
                Title = title,
                Tags = "测试",
                Notes = "测试备注",
                OriginalImagePath = "/test/original.png",
                ProcessMode = ProcessMode.Original
            };
        }
    }
}
