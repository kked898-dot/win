# Report Materials - CourseScan Pro

## 1. 项目简介

CourseScan Pro 是一个基于 C# WinForms 开发的桌面应用程序，旨在帮助学生高效管理和增强课程学习资料。该应用程序支持导入手机拍摄的课堂笔记、试卷、板书等图片，通过 OpenCvSharp 实现灰度化、二值化、锐化、去噪、对比度增强等图像处理功能，让学习资料更清晰。同时提供资料归档功能，用户可以填写课程名称、资料标题、标签和备注，将处理后的图片保存到本地，并使用 SQLite 数据库记录资料信息，方便后续查询和打开。

## 2. 功能模块说明

### 2.1 图片导入模块

图片导入模块负责从本地选择图片文件。用户点击"导入图片"按钮后，弹出文件选择对话框，支持 jpg、jpeg、png、bmp 等常见图片格式。选择文件后，程序会验证文件格式和存在性，然后在左侧 PictureBox 中显示原图预览。如果格式不支持或文件不存在，会弹出友好的错误提示。

### 2.2 图像处理模块

图像处理模块使用 OpenCvSharp4 库实现多种图像增强功能。支持的处理模式包括：灰度化（将彩色图片转为灰度图）、二值化（将图片转为黑白两色）、锐化（增强边缘和细节）、去噪（减少图片噪点）、对比度增强（使用 CLAHE 算法）、左旋转90度、右旋转90度。用户选择处理模式后，点击"应用处理"按钮，右侧 PictureBox 显示处理效果。

### 2.3 资料归档模块

资料归档模块负责保存处理后的图片和资料信息。用户需要填写课程名称、资料标题、标签和备注，选择处理方式后，点击"保存归档"按钮。程序会生成规范的文件名（时间戳_标题_处理方式.png），将处理后的图片保存到 CourseScanData/Processed/课程名称/ 目录，同时在 SQLite 数据库中创建一条资料记录。

### 2.4 查询管理模块

查询管理模块提供多维度的资料查询功能。用户可以按课程名称、标签、处理方式筛选资料记录。查询结果显示在下方的 DataGridView 中，点击某条记录可以回填信息到右侧输入区，并显示原图和处理图。点击"打开原图"或"打开处理图"按钮，可以使用系统默认程序打开对应文件。

### 2.5 统计模块

统计模块在界面底部实时显示资料统计数据。包括资料总数和今日新增数量。当用户进行筛选查询时，还会显示当前筛选结果的数量。统计信息帮助用户快速了解资料管理的整体情况。

## 3. 核心代码清单

| 文件路径 | 作用 | 适合分析的原因 |
|----------|------|----------------|
| CourseScanPro.Core/Services/ImageProcessService.cs | 图像处理服务 | 展示 OpenCvSharp 图像处理 API 的使用 |
| CourseScanPro.Core/Services/DocumentService.cs | 资料业务服务 | 展示业务逻辑封装和数据验证 |
| CourseScanPro.Core/Repositories/ScanDocumentRepository.cs | 数据访问层 | 展示 SQLite 参数化查询 |
| CourseScanPro.WinForms/Forms/MainForm.cs | 主窗体逻辑 | 展示 WinForms 事件驱动编程 |
| CourseScanPro.Tests/ImageProcessServiceTests.cs | 图像处理测试 | 展示 TDD 测试用例设计 |
| CourseScanPro.Core/Utils/FileValidator.cs | 文件验证工具 | 展示输入验证和防御性编程 |

## 4. 关键代码解析建议

### 4.1 图像处理核心代码

```csharp
// ImageProcessService.cs - 图像处理方法
public Mat ProcessImage(Mat src, ProcessMode mode)
{
    return mode switch
    {
        ProcessMode.Original => src.Clone(),
        ProcessMode.Grayscale => ToGrayscale(src),
        ProcessMode.Binary => ToBinary(src),
        ProcessMode.Sharpen => ToSharpen(src),
        ProcessMode.Denoise => ToDenoise(src),
        ProcessMode.ContrastEnhance => ToContrastEnhance(src),
        ProcessMode.RotateLeft => Rotate(src, -90),
        ProcessMode.RotateRight => Rotate(src, 90),
        _ => throw new ArgumentException($"不支持的处理模式: {mode}")
    };
}
```

**设计思路**：
- 使用策略模式，根据处理模式调用不同的处理方法
- 每个处理方法独立封装，职责单一
- 使用 switch 表达式简化代码
- 异常处理确保无效输入不会导致程序崩溃

### 4.2 参数化查询代码

```csharp
// ScanDocumentRepository.cs - 添加资料记录
public int AddDocument(ScanDocument document)
{
    var command = connection.CreateCommand();
    command.CommandText = @"
        INSERT INTO ScanDocuments (CourseName, Title, Tags, Notes, ...)
        VALUES (@CourseName, @Title, @Tags, @Notes, ...);
        SELECT last_insert_rowid();";

    // 使用参数化查询，避免 SQL 注入
    command.Parameters.AddWithValue("@CourseName", document.CourseName);
    command.Parameters.AddWithValue("@Title", document.Title);
    // ...

    var result = command.ExecuteScalar();
    return Convert.ToInt32(result);
}
```

**设计思路**：
- 使用参数化查询（@Parameter）防止 SQL 注入
- 使用 `SELECT last_insert_rowid()` 获取新插入记录的 ID
- 参数与值一一对应，代码清晰易读

### 4.3 业务验证代码

```csharp
// DocumentService.cs - 保存资料验证
public int SaveDocument(ScanDocument document, string processedImagePath)
{
    ValidateDocument(document);
    // ...
}

private void ValidateDocument(ScanDocument document)
{
    if (document == null)
        throw new ArgumentNullException(nameof(document));
    if (string.IsNullOrWhiteSpace(document.CourseName))
        throw new ArgumentException("课程名称不能为空", nameof(document));
    if (string.IsNullOrWhiteSpace(document.Title))
        throw new ArgumentException("资料标题不能为空", nameof(document));
}
```

**设计思路**：
- 在业务逻辑层进行数据验证
- 使用异常向调用者反馈验证失败原因
- 验证规则清晰明确

## 5. RDD 实践说明

| 用户需求 | 对应功能 | 实现说明 |
|----------|----------|----------|
| 手机拍摄的笔记经常光线暗、文字不清 | 图像处理模块 | 使用 OpenCvSharp 实现灰度化、二值化、锐化、对比度增强等处理 |
| 课程资料图片分散，不方便管理 | 资料归档模块 | 按课程名称建立目录结构，SQLite 记录资料信息 |
| 处理后的图片需要记录来源信息 | 数据库模块 | 设计 ScanDocument 实体，保存课程、标题、标签等信息 |
| 需要快速查找和打开特定资料 | 查询模块 | 支持按课程、标签、处理方式多维度筛选 |

## 6. TDD 实践说明

| 测试用例 | 测试意义 |
|----------|----------|
| IsSupportedImageFormat_SupportedFormats | 验证文件格式校验逻辑 |
| SaveDocument_EmptyCourseName | 验证业务规则：课程名称不能为空 |
| ProcessImage_Grayscale | 验证图像处理功能：灰度化 |
| ProcessImage_Binary | 验证图像处理功能：二值化 |
| SearchByCourse | 验证查询功能：按课程筛选 |

## 7. AI 辅助编程 Prompt 作品集草稿

### Prompt 1：项目初始化与架构设计

**Prompt 内容**：
```
请帮我创建一个 C# WinForms 项目，项目名称为 CourseScanPro，要求：
1. 使用 .NET 8 框架
2. 采用三层架构：WinForms 界面层、Core 业务逻辑层、Tests 测试层
3. 使用 OpenCvSharp4 进行图像处理
4. 使用 SQLite 本地数据库
5. 创建资料管理的基本数据模型
6. 生成 xUnit 测试项目
```

**期望 Claude 完成什么任务**：
创建完整的解决方案结构，包括三个项目，配置项目引用和 NuGet 包，创建基本的数据模型和接口定义。

### Prompt 2：图像处理与业务逻辑实现

**Prompt 内容**：
```
请帮我实现 CourseScanPro 项目的图像处理和业务逻辑层，要求：
1. 使用 OpenCvSharp 实现灰度化、二值化、锐化、去噪、对比度增强、旋转等处理
2. 实现 DocumentService 类，封装资料管理的业务逻辑
3. 实现 FileStorageService 类，管理文件存储路径
4. 实现 ScanDocumentRepository 类，使用参数化查询操作 SQLite 数据库
```

**期望 Claude 完成什么任务**：
实现完整的图像处理服务、业务逻辑层和数据访问层代码。

### Prompt 3：TDD 测试与文档补充

**Prompt 内容**：
```
请帮我编写 CourseScanPro 项目的单元测试，要求：
1. 使用 xUnit 测试框架
2. 覆盖文件验证、图像处理、资料服务的核心功能
3. 使用临时 SQLite 数据库文件，避免污染正式数据库
4. 测试图片在测试中动态创建
5. 生成测试报告文档
```

**期望 Claude 完成什么任务**：
生成完整的单元测试代码，覆盖所有核心功能，生成测试报告。

## 8. AI 生成代码的人机审核报告草稿

### 8.1 审核对象

审核的是 `CourseScanPro.Core/Services/ImageProcessService.cs` 文件中的图像处理代码。

### 8.2 人工审核发现的问题

1. **资源释放问题**：处理后的 Mat 对象需要手动释放
2. **异常处理不足**：某些边界情况可能导致程序崩溃
3. **性能问题**：某些处理方法可能较慢

### 8.3 修改措施与原因

1. 使用 using 语句确保 Mat 对象正确释放
2. 添加异常处理，提供友好的错误提示
3. 优化算法，减少不必要的计算

### 8.4 对 AI 辅助编程的认识

**优势**：
- 快速生成样板代码
- 提供常见模式的实现
- 加速开发迭代

**局限**：
- 需要人工审查代码质量
- 复杂业务逻辑需要人工设计
- 性能优化需要人工分析

## 9. 建议截图清单

| 序号 | 截图位置 | 用于报告部分 |
|------|----------|--------------|
| 1 | Visual Studio 项目结构 | 项目架构说明 |
| 2 | 程序主界面 | 功能介绍 |
| 3 | 图片导入和预览 | 功能演示 |
| 4 | 图像处理效果对比 | 功能演示 |
| 5 | 资料归档填写信息 | 功能演示 |
| 6 | 查询结果显示 | 功能演示 |
| 7 | 统计信息区域 | 功能演示 |
| 8 | dotnet test 测试通过 | 测试验证 |
| 9 | Project_Proposal.md 文档 | 文档展示 |
| 10 | Testing_Report.md 文档 | 文档展示 |

---

*文档生成日期：2026年6月26日*
