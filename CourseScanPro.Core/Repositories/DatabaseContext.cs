using Microsoft.Data.Sqlite;

namespace CourseScanPro.Core.Repositories
{
    /// <summary>
    /// 数据库上下文，负责SQLite连接管理
    /// </summary>
    public class DatabaseContext : IDisposable
    {
        private readonly string _connectionString;
        private SqliteConnection? _connection;
        private bool _disposed;

        /// <summary>
        /// 初始化数据库上下文
        /// </summary>
        /// <param name="dbPath">数据库文件路径</param>
        public DatabaseContext(string dbPath = "coursescandb.db")
        {
            // 使用连接池禁用，确保连接可以完全释放
            _connectionString = $"Data Source={dbPath};Pooling=False";
        }

        /// <summary>
        /// 获取数据库连接
        /// </summary>
        public SqliteConnection GetConnection()
        {
            if (_connection == null || _connection.State != System.Data.ConnectionState.Open)
            {
                _connection?.Dispose();
                _connection = new SqliteConnection(_connectionString);
                _connection.Open();
            }
            return _connection;
        }

        /// <summary>
        /// 关闭数据库连接
        /// </summary>
        public void CloseConnection()
        {
            if (_connection != null)
            {
                if (_connection.State == System.Data.ConnectionState.Open)
                {
                    _connection.Close();
                }
                _connection.Dispose();
                _connection = null;
            }
        }

        /// <summary>
        /// 初始化数据库，创建ScanDocuments表
        /// </summary>
        public void InitializeDatabase()
        {
            var connection = GetConnection();
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS ScanDocuments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CourseName TEXT NOT NULL,
                    Title TEXT NOT NULL,
                    Tags TEXT DEFAULT '',
                    Notes TEXT DEFAULT '',
                    OriginalImagePath TEXT NOT NULL,
                    ProcessedImagePath TEXT DEFAULT '',
                    ProcessMode INTEGER DEFAULT 0,
                    CreatedAt TEXT NOT NULL,
                    UpdatedAt TEXT NOT NULL
                )";
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                CloseConnection();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
