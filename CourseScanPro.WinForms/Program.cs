using CourseScanPro.Core.Repositories;
using CourseScanPro.Core.Services;
using CourseScanPro.WinForms.Forms;

namespace CourseScanPro.WinForms;

static class Program
{
    /// <summary>
    /// 应用程序主入口点
    /// </summary>
    [STAThread]
    static void Main()
    {
        // 初始化Windows窗体
        ApplicationConfiguration.Initialize();

        // 初始化数据库
        var dbContext = new DatabaseContext("coursescandb.db");
        dbContext.InitializeDatabase();

        // 初始化服务
        var repository = new ScanDocumentRepository(dbContext);
        var storageService = new FileStorageService("CourseScanData");
        var documentService = new DocumentService(repository, storageService);
        var imageProcessService = new ImageProcessService();

        // 启动主窗体
        Application.Run(new MainForm(documentService, imageProcessService, storageService));
    }
}
