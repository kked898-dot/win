using CourseScanPro.Core.Enums;
using CourseScanPro.Core.Models;
using CourseScanPro.Core.Services;
using CourseScanPro.Core.Utils;

namespace CourseScanPro.WinForms.Forms
{
    /// <summary>
    /// 主窗体 - 课程资料智能扫描归档工具
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly DocumentService _documentService;
        private readonly ImageProcessService _imageProcessService;
        private readonly FileStorageService _storageService;

        private string _currentOriginalPath = string.Empty;
        private string _currentProcessedPath = string.Empty;
        private int _selectedDocumentId = 0;

        // 颜色定义
        private readonly Color ColorPrimary = Color.FromArgb(37, 99, 235);
        private readonly Color ColorSuccess = Color.FromArgb(22, 163, 74);
        private readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
        private readonly Color ColorSecondary = Color.FromArgb(107, 114, 128);

        /// <summary>
        /// 初始化主窗体
        /// </summary>
        public MainForm(DocumentService documentService, ImageProcessService imageProcessService, FileStorageService storageService)
        {
            _documentService = documentService;
            _imageProcessService = imageProcessService;
            _storageService = storageService;

            InitializeComponent();
            StyleAllButtons();
            SetDataGridViewStyle();
            LoadFormData();
            RefreshDocumentList();
            RefreshStatistics();
        }

        /// <summary>
        /// 统一按钮样式
        /// </summary>
        private void StyleButton(Button btn, Color color)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular);
            btn.Height = 32;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// 设置所有按钮样式
        /// </summary>
        private void StyleAllButtons()
        {
            StyleButton(btnImport, ColorSuccess);
            StyleButton(btnOpenOriginal, ColorSecondary);
            StyleButton(btnApplyProcess, ColorPrimary);
            StyleButton(btnOpenProcessed, ColorSecondary);
            StyleButton(btnSaveArchive, ColorPrimary);
            StyleButton(btnDelete, ColorDanger);
            StyleButton(btnSearch, ColorPrimary);
            StyleButton(btnReset, ColorSecondary);
        }

        /// <summary>
        /// 设置DataGridView样式
        /// </summary>
        private void SetDataGridViewStyle()
        {
            dgvDocuments.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 242, 247);
            dgvDocuments.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            dgvDocuments.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            dgvDocuments.DefaultCellStyle.BackColor = Color.White;
            dgvDocuments.DefaultCellStyle.ForeColor = Color.FromArgb(55, 65, 81);
            dgvDocuments.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgvDocuments.DefaultCellStyle.SelectionForeColor = Color.FromArgb(37, 99, 235);
            dgvDocuments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgvDocuments.GridColor = Color.FromArgb(243, 244, 246);
        }

        /// <summary>
        /// 初始化窗体数据
        /// </summary>
        private void LoadFormData()
        {
            // 初始化处理方式下拉框（使用中文）
            var modes = Enum.GetValues(typeof(ProcessMode)).Cast<ProcessMode>();
            foreach (var mode in modes)
            {
                cmbProcessMode.Items.Add(ImageProcessService.GetChineseName(mode));
            }
            cmbProcessMode.SelectedIndex = 0;

            // 初始化筛选处理方式下拉框
            cmbFilterProcessMode.Items.Add("全部");
            foreach (var mode in modes)
            {
                cmbFilterProcessMode.Items.Add(ImageProcessService.GetChineseName(mode));
            }
            cmbFilterProcessMode.SelectedIndex = 0;
        }

        /// <summary>
        /// 刷新资料列表
        /// </summary>
        private void RefreshDocumentList()
        {
            try
            {
                var documents = _documentService.GetAllDocuments();
                dgvDocuments.DataSource = null;

                if (documents.Count > 0)
                {
                    dgvDocuments.DataSource = documents.Select(d => new
                    {
                        d.Id,
                        课程名称 = d.CourseName,
                        资料标题 = d.Title,
                        标签 = d.Tags,
                        处理方式 = ImageProcessService.GetChineseName(d.ProcessMode),
                        创建时间 = d.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                    }).ToList();
                }

                // 设置列宽
                if (dgvDocuments.Columns.Count > 0)
                {
                    foreach (DataGridViewColumn column in dgvDocuments.Columns)
                    {
                        switch (column.Name)
                        {
                            case "Id": column.Width = 50; break;
                            case "课程名称": column.FillWeight = 15; break;
                            case "资料标题": column.FillWeight = 25; break;
                            case "标签": column.FillWeight = 20; break;
                            case "处理方式": column.FillWeight = 15; break;
                            case "创建时间": column.FillWeight = 20; break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"刷新列表失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 刷新统计信息
        /// </summary>
        private void RefreshStatistics()
        {
            var stats = _documentService.GetStatistics();
            lblStatTotalValue.Text = stats.TotalCount.ToString();
            lblStatTodayValue.Text = stats.TodayCount.ToString();
            lblStatFilteredValue.Text = dgvDocuments.Rows.Count.ToString();

            // 更新当前处理方式
            if (cmbProcessMode.SelectedItem != null)
            {
                lblStatModeValue.Text = cmbProcessMode.SelectedItem.ToString();
            }
        }

        /// <summary>
        /// 导入图片按钮点击事件
        /// </summary>
        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                using var openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = FileValidator.GetImageFilterString();
                openFileDialog.Title = "选择要导入的图片";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var filePath = openFileDialog.FileName;
                    var (isValid, errorMessage) = FileValidator.ValidateImageFile(filePath);

                    if (!isValid)
                    {
                        MessageBox.Show(errorMessage, "文件验证失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 保存原图路径
                    _currentOriginalPath = filePath;

                    // 显示原图
                    using var originalImage = System.Drawing.Image.FromFile(filePath);
                    picOriginal.Image = new System.Drawing.Bitmap(originalImage);

                    // 清空处理图
                    picProcessed.Image = null;
                    _currentProcessedPath = string.Empty;

                    MessageBox.Show("图片导入成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导入图片失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 应用处理按钮点击事件
        /// </summary>
        private void btnApplyProcess_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_currentOriginalPath))
                {
                    MessageBox.Show("请先导入图片", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 获取选中的处理模式（中文名称）
                var selectedName = cmbProcessMode.SelectedItem.ToString()!;
                var processMode = ImageProcessService.GetModeFromChineseName(selectedName);

                // 处理图片
                using var processedMat = _imageProcessService.ProcessImage(_currentOriginalPath, processMode);
                using var processedBitmap = _imageProcessService.MatToBitmap(processedMat);

                // 显示处理结果
                picProcessed.Image = new System.Drawing.Bitmap(processedBitmap);

                // 更新统计
                lblStatModeValue.Text = ImageProcessService.GetChineseName(processMode);

                MessageBox.Show($"图像处理完成！模式: {ImageProcessService.GetChineseName(processMode)}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"处理图像失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 保存归档按钮点击事件
        /// </summary>
        private void btnSaveArchive_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(_currentOriginalPath))
                {
                    MessageBox.Show("请先导入图片", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (string.IsNullOrEmpty(_currentProcessedPath) && picProcessed.Image == null)
                {
                    MessageBox.Show("请先应用图像处理", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var processMode = ImageProcessService.GetModeFromChineseName(cmbProcessMode.SelectedItem.ToString()!);

                // 生成处理后图片保存路径
                var processedPath = _storageService.GenerateProcessedImagePath(
                    txtCourseName.Text.Trim(),
                    txtTitle.Text.Trim(),
                    processMode);

                // 如果有处理后的图片，保存它
                if (picProcessed.Image != null)
                {
                    // 先处理图片并保存
                    using var processedMat = _imageProcessService.ProcessImage(_currentOriginalPath, processMode);
                    _storageService.SaveProcessedImage(processedPath, processedMat);
                }

                // 创建资料记录
                var document = new ScanDocument
                {
                    CourseName = txtCourseName.Text.Trim(),
                    Title = txtTitle.Text.Trim(),
                    Tags = txtTags.Text.Trim(),
                    Notes = txtNotes.Text.Trim(),
                    OriginalImagePath = _currentOriginalPath,
                    ProcessedImagePath = processedPath,
                    ProcessMode = processMode
                };

                // 保存到数据库
                var id = _documentService.SaveDocument(document, processedPath);

                MessageBox.Show($"资料归档成功！ID: {id}", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 清空表单并刷新列表
                ClearForm();
                RefreshDocumentList();
                RefreshStatistics();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除记录按钮点击事件
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedDocumentId == 0)
                {
                    MessageBox.Show("请先选择要删除的记录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var result = MessageBox.Show("确定要删除这条记录吗？", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    var success = _documentService.DeleteDocument(_selectedDocumentId);
                    if (success)
                    {
                        MessageBox.Show("删除成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        RefreshDocumentList();
                        RefreshStatistics();
                    }
                    else
                    {
                        MessageBox.Show("删除失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 打开原图按钮点击事件
        /// </summary>
        private void btnOpenOriginal_Click(object sender, EventArgs e)
        {
            OpenFile(_currentOriginalPath, "原图");
        }

        /// <summary>
        /// 打开处理图按钮点击事件
        /// </summary>
        private void btnOpenProcessed_Click(object sender, EventArgs e)
        {
            OpenFile(_currentProcessedPath, "处理图");
        }

        /// <summary>
        /// 打开文件的通用方法
        /// </summary>
        private void OpenFile(string filePath, string fileType)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    MessageBox.Show($"请先选择{fileType}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"{fileType}文件不存在，请检查路径", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var process = new System.Diagnostics.Process();
                process.StartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                };
                process.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开{fileType}失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 查询按钮点击事件
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var documents = new List<ScanDocument>();

                // 按课程名称查询
                if (!string.IsNullOrWhiteSpace(txtFilterCourse.Text))
                {
                    documents = _documentService.SearchByCourse(txtFilterCourse.Text.Trim());
                }
                // 按标签查询
                else if (!string.IsNullOrWhiteSpace(txtFilterTag.Text))
                {
                    documents = _documentService.SearchByTag(txtFilterTag.Text.Trim());
                }
                // 按处理方式查询
                else if (cmbFilterProcessMode.SelectedIndex > 0)
                {
                    var processMode = ImageProcessService.GetModeFromChineseName(cmbFilterProcessMode.SelectedItem.ToString()!);
                    documents = _documentService.SearchByProcessMode(processMode);
                }
                else
                {
                    documents = _documentService.GetAllDocuments();
                }

                // 刷新列表
                dgvDocuments.DataSource = null;
                dgvDocuments.DataSource = documents.Select(d => new
                {
                    d.Id,
                    课程名称 = d.CourseName,
                    资料标题 = d.Title,
                    标签 = d.Tags,
                    处理方式 = d.ProcessMode.ToString(),
                    创建时间 = d.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                }).ToList();

                // 更新统计信息
                RefreshStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 重置按钮点击事件
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtFilterCourse.Text = string.Empty;
            txtFilterTag.Text = string.Empty;
            cmbFilterProcessMode.SelectedIndex = 0;
            RefreshDocumentList();
            RefreshStatistics();
        }

        /// <summary>
        /// DataGridView行选择事件
        /// </summary>
        private void dgvDocuments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvDocuments.Rows.Count)
            {
                var row = dgvDocuments.Rows[e.RowIndex];
                var id = Convert.ToInt32(row.Cells["Id"].Value);
                var document = _documentService.GetDocumentById(id);

                if (document != null)
                {
                    _selectedDocumentId = document.Id;
                    _currentOriginalPath = document.OriginalImagePath;
                    _currentProcessedPath = document.ProcessedImagePath;

                    // 回填信息
                    txtCourseName.Text = document.CourseName;
                    txtTitle.Text = document.Title;
                    txtTags.Text = document.Tags;
                    txtNotes.Text = document.Notes;
                    cmbProcessMode.SelectedItem = ImageProcessService.GetChineseName(document.ProcessMode);

                    // 显示原图
                    if (File.Exists(document.OriginalImagePath))
                    {
                        using var image = System.Drawing.Image.FromFile(document.OriginalImagePath);
                        picOriginal.Image = new System.Drawing.Bitmap(image);
                    }

                    // 显示处理图
                    if (File.Exists(document.ProcessedImagePath))
                    {
                        using var image = System.Drawing.Image.FromFile(document.ProcessedImagePath);
                        picProcessed.Image = new System.Drawing.Bitmap(image);
                    }
                }
            }
        }

        /// <summary>
        /// 清空表单
        /// </summary>
        private void ClearForm()
        {
            _selectedDocumentId = 0;
            _currentOriginalPath = string.Empty;
            _currentProcessedPath = string.Empty;

            txtCourseName.Text = string.Empty;
            txtTitle.Text = string.Empty;
            txtTags.Text = string.Empty;
            txtNotes.Text = string.Empty;
            cmbProcessMode.SelectedIndex = 0;

            picOriginal.Image = null;
            picProcessed.Image = null;
        }
    }
}
