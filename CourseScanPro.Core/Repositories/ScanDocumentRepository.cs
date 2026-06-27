using Microsoft.Data.Sqlite;
using CourseScanPro.Core.Enums;
using CourseScanPro.Core.Models;

namespace CourseScanPro.Core.Repositories
{
    /// <summary>
    /// 扫描资料仓储实现类
    /// </summary>
    public class ScanDocumentRepository : IScanDocumentRepository
    {
        private readonly DatabaseContext _dbContext;

        /// <summary>
        /// 初始化仓储
        /// </summary>
        /// <param name="dbContext">数据库上下文</param>
        public ScanDocumentRepository(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// 添加资料记录
        /// </summary>
        public int AddDocument(ScanDocument document)
        {
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO ScanDocuments (CourseName, Title, Tags, Notes, OriginalImagePath, ProcessedImagePath, ProcessMode, CreatedAt, UpdatedAt)
                VALUES (@CourseName, @Title, @Tags, @Notes, @OriginalImagePath, @ProcessedImagePath, @ProcessMode, @CreatedAt, @UpdatedAt);
                SELECT last_insert_rowid();";

            // 使用参数化查询，避免SQL注入
            command.Parameters.AddWithValue("@CourseName", document.CourseName);
            command.Parameters.AddWithValue("@Title", document.Title);
            command.Parameters.AddWithValue("@Tags", document.Tags);
            command.Parameters.AddWithValue("@Notes", document.Notes);
            command.Parameters.AddWithValue("@OriginalImagePath", document.OriginalImagePath);
            command.Parameters.AddWithValue("@ProcessedImagePath", document.ProcessedImagePath);
            command.Parameters.AddWithValue("@ProcessMode", (int)document.ProcessMode);
            command.Parameters.AddWithValue("@CreatedAt", document.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@UpdatedAt", document.UpdatedAt.ToString("yyyy-MM-dd HH:mm:ss"));

            var result = command.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// 更新资料记录
        /// </summary>
        public bool UpdateDocument(ScanDocument document)
        {
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE ScanDocuments
                SET CourseName = @CourseName,
                    Title = @Title,
                    Tags = @Tags,
                    Notes = @Notes,
                    OriginalImagePath = @OriginalImagePath,
                    ProcessedImagePath = @ProcessedImagePath,
                    ProcessMode = @ProcessMode,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id";

            command.Parameters.AddWithValue("@Id", document.Id);
            command.Parameters.AddWithValue("@CourseName", document.CourseName);
            command.Parameters.AddWithValue("@Title", document.Title);
            command.Parameters.AddWithValue("@Tags", document.Tags);
            command.Parameters.AddWithValue("@Notes", document.Notes);
            command.Parameters.AddWithValue("@OriginalImagePath", document.OriginalImagePath);
            command.Parameters.AddWithValue("@ProcessedImagePath", document.ProcessedImagePath);
            command.Parameters.AddWithValue("@ProcessMode", (int)document.ProcessMode);
            command.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            var rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        /// <summary>
        /// 删除资料记录
        /// </summary>
        public bool DeleteDocument(int documentId)
        {
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM ScanDocuments WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", documentId);

            var rowsAffected = command.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        /// <summary>
        /// 根据ID获取资料记录
        /// </summary>
        public ScanDocument? GetDocumentById(int documentId)
        {
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM ScanDocuments WHERE Id = @Id";
            command.Parameters.AddWithValue("@Id", documentId);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return MapToScanDocument(reader);
            }
            return null;
        }

        /// <summary>
        /// 获取所有资料记录
        /// </summary>
        public List<ScanDocument> GetAllDocuments()
        {
            var documents = new List<ScanDocument>();
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM ScanDocuments ORDER BY CreatedAt DESC";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                documents.Add(MapToScanDocument(reader));
            }
            return documents;
        }

        /// <summary>
        /// 按课程名称查询
        /// </summary>
        public List<ScanDocument> GetDocumentsByCourse(string courseName)
        {
            var documents = new List<ScanDocument>();
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM ScanDocuments WHERE CourseName LIKE @CourseName ORDER BY CreatedAt DESC";
            command.Parameters.AddWithValue("@CourseName", $"%{courseName}%");

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                documents.Add(MapToScanDocument(reader));
            }
            return documents;
        }

        /// <summary>
        /// 按标签查询
        /// </summary>
        public List<ScanDocument> GetDocumentsByTag(string tag)
        {
            var documents = new List<ScanDocument>();
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM ScanDocuments WHERE Tags LIKE @Tag ORDER BY CreatedAt DESC";
            command.Parameters.AddWithValue("@Tag", $"%{tag}%");

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                documents.Add(MapToScanDocument(reader));
            }
            return documents;
        }

        /// <summary>
        /// 按处理方式查询
        /// </summary>
        public List<ScanDocument> GetDocumentsByProcessMode(ProcessMode processMode)
        {
            var documents = new List<ScanDocument>();
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM ScanDocuments WHERE ProcessMode = @ProcessMode ORDER BY CreatedAt DESC";
            command.Parameters.AddWithValue("@ProcessMode", (int)processMode);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                documents.Add(MapToScanDocument(reader));
            }
            return documents;
        }

        /// <summary>
        /// 统计资料数量
        /// </summary>
        public ScanStatistics GetStatistics()
        {
            var connection = _dbContext.GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT
                    COUNT(*) as TotalCount,
                    IFNULL(SUM(CASE WHEN DATE(CreatedAt) = DATE('now', 'localtime') THEN 1 ELSE 0 END), 0) as TodayCount
                FROM ScanDocuments";

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new ScanStatistics
                {
                    TotalCount = reader.GetInt32(0),
                    TodayCount = reader.GetInt32(1)
                };
            }
            return new ScanStatistics();
        }

        /// <summary>
        /// 将数据库读取器映射到ScanDocument对象
        /// </summary>
        private ScanDocument MapToScanDocument(SqliteDataReader reader)
        {
            return new ScanDocument
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                CourseName = reader.GetString(reader.GetOrdinal("CourseName")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Tags = reader.GetString(reader.GetOrdinal("Tags")),
                Notes = reader.GetString(reader.GetOrdinal("Notes")),
                OriginalImagePath = reader.GetString(reader.GetOrdinal("OriginalImagePath")),
                ProcessedImagePath = reader.GetString(reader.GetOrdinal("ProcessedImagePath")),
                ProcessMode = (ProcessMode)reader.GetInt32(reader.GetOrdinal("ProcessMode")),
                CreatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("CreatedAt"))),
                UpdatedAt = DateTime.Parse(reader.GetString(reader.GetOrdinal("UpdatedAt")))
            };
        }
    }
}
