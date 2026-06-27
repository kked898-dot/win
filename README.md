# CourseScan Pro 课程资料智能扫描归档工具

## 项目简介

CourseScan Pro 是一个面向学生课程资料整理场景的 Windows 桌面应用。用户可以导入手机拍摄的试卷、课堂笔记、板书、实验报告截图或课件图片，对图片进行灰度化、二值化、锐化、去噪、对比度增强、旋转等处理，让学习资料更清晰；然后填写课程名称、资料标题、标签和备注，将处理后的图片保存到本地，并使用 SQLite 保存资料记录，方便后续查询和打开。

## 功能列表

### 图片导入
- 通过文件对话框选择图片
- 支持 jpg、jpeg、png、bmp 格式
- 原图预览显示

### 图像处理
- 灰度化处理
- 二值化处理
- 锐化处理
- 去噪处理
- 对比度增强
- 左旋转90度
- 右旋转90度

### 资料归档
- 填写课程名称、资料标题、标签、备注
- 保存处理后的图片到本地
- SQLite 保存资料记录

### 查询管理
- 按课程名称查询
- 按标签查询
- 按处理方式查询
- 打开原图或处理图
- 删除资料记录

### 统计信息
- 资料总数
- 今日新增数量

## 技术栈

- **开发语言**：C# 12
- **运行框架**：.NET 8
- **UI 框架**：WinForms
- **图像处理**：OpenCvSharp4
- **数据库**：SQLite (Microsoft.Data.Sqlite)
- **测试框架**：xUnit

## 运行方式

### 环境要求
- Windows 10/11
- .NET 8 SDK
- Visual Studio 2022（推荐）

### 运行步骤

1. 克隆项目
```bash
git clone https://github.com/yourname/CourseScanPro.git
cd CourseScanPro
```

2. 还原依赖
```bash
dotnet restore
```

3. 编译项目
```bash
dotnet build
```

4. 运行程序
```bash
dotnet run --project CourseScanPro.WinForms
```

### 使用 Visual Studio 运行
1. 打开 `CourseScanPro.sln`
2. 将 `CourseScanPro.WinForms` 设为启动项目
3. 按 F5 运行

## 测试方式

```bash
# 运行所有测试
dotnet test

# 查看详细输出
dotnet test --logger "console;verbosity=detailed"
```

## 项目结构

```
CourseScanPro/
├── CourseScanPro.WinForms/           Windows窗体项目
│   ├── Forms/
│   │   ├── MainForm.cs              主窗体逻辑
│   │   └── MainForm.Designer.cs     主窗体设计器
│   └── Program.cs                   程序入口
│
├── CourseScanPro.Core/               核心业务逻辑类库
│   ├── Models/
│   │   ├── ScanDocument.cs          资料实体
│   │   └── ScanStatistics.cs        统计数据模型
│   ├── Enums/
│   │   └── ProcessMode.cs           处理模式枚举
│   ├── Services/
│   │   ├── ImageProcessService.cs   图像处理服务
│   │   ├── DocumentService.cs       资料业务服务
│   │   └── FileStorageService.cs    文件存储服务
│   ├── Repositories/
│   │   ├── DatabaseContext.cs       数据库上下文
│   │   ├── IScanDocumentRepository.cs 仓储接口
│   │   └── ScanDocumentRepository.cs 仓储实现
│   └── Utils/
│       └── FileValidator.cs         文件验证工具
│
├── CourseScanPro.Tests/              测试项目
│   ├── FileValidatorTests.cs        文件验证测试
│   ├── DocumentServiceTests.cs      资料服务测试
│   └── ImageProcessServiceTests.cs  图像处理测试
│
├── Project_Proposal.md              项目提案
├── Testing_Report.md                测试报告
├── README.md                        项目说明（本文件）
└── Report_Materials.md              课程报告素材
```

## 截图位置说明

课程报告中建议截图：

1. **主界面截图** - 展示完整的用户界面布局
2. **图片预览截图** - 展示原图和处理效果图对比
3. **图像处理截图** - 展示不同处理模式的效果
4. **资料归档截图** - 展示填写信息并保存
5. **查询结果截图** - 展示按条件筛选结果
6. **统计信息截图** - 展示底部统计数据
7. **测试通过截图** - 展示 dotnet test 结果

## NuGet 包安装命令

```bash
# Core 项目
dotnet add package OpenCvSharp4
dotnet add package OpenCvSharp4.runtime.win
dotnet add package Microsoft.Data.Sqlite
dotnet add package System.Drawing.Common

# Tests 项目
dotnet add package Moq
dotnet add package Microsoft.Data.Sqlite
dotnet add package OpenCvSharp4
```

---

*最后更新：2026年6月26日*
