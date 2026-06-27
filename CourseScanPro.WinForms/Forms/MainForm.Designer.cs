namespace CourseScanPro.WinForms.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvDocuments = new DataGridView();
            this.picOriginal = new PictureBox();
            this.picProcessed = new PictureBox();
            this.txtCourseName = new TextBox();
            this.txtTitle = new TextBox();
            this.txtTags = new TextBox();
            this.txtNotes = new TextBox();
            this.cmbProcessMode = new ComboBox();
            this.cmbFilterProcessMode = new ComboBox();
            this.txtFilterCourse = new TextBox();
            this.txtFilterTag = new TextBox();
            this.btnImport = new Button();
            this.btnApplyProcess = new Button();
            this.btnSaveArchive = new Button();
            this.btnDelete = new Button();
            this.btnOpenOriginal = new Button();
            this.btnOpenProcessed = new Button();
            this.btnSearch = new Button();
            this.btnReset = new Button();
            this.lblCourseName = new Label();
            this.lblTitle = new Label();
            this.lblTags = new Label();
            this.lblNotes = new Label();
            this.lblProcessMode = new Label();
            this.lblFilterCourse = new Label();
            this.lblFilterTag = new Label();
            this.lblFilterProcessMode = new Label();
            this.lblStatistics = new Label();
            this.rootLayout = new TableLayoutPanel();
            this.pnlHeader = new Panel();
            this.lblTitleMain = new Label();
            this.lblSubTitle = new Label();
            this.lblFeatures = new Label();
            this.mainLayout = new TableLayoutPanel();
            this.pnlOriginalCard = new Panel();
            this.pnlProcessedCard = new Panel();
            this.pnlInfoCard = new Panel();
            this.originalCardLayout = new TableLayoutPanel();
            this.lblOriginalTitle = new Label();
            this.processedCardLayout = new TableLayoutPanel();
            this.lblProcessedTitle = new Label();
            this.infoCardLayout = new TableLayoutPanel();
            this.lblInfoTitle = new Label();
            this.infoFormLayout = new TableLayoutPanel();
            this.pnlOriginalButtons = new Panel();
            this.pnlProcessedButtons = new Panel();
            this.pnlButtons = new FlowLayoutPanel();
            this.pnlQueryCard = new Panel();
            this.queryLayout = new FlowLayoutPanel();
            this.pnlRecordCard = new Panel();
            this.statsLayout = new TableLayoutPanel();
            this.lblStatTotal = new Label();
            this.lblStatToday = new Label();
            this.lblStatFiltered = new Label();
            this.lblStatMode = new Label();
            this.lblStatTotalValue = new Label();
            this.lblStatTodayValue = new Label();
            this.lblStatFilteredValue = new Label();
            this.lblStatModeValue = new Label();
            this.pnlButtons = new FlowLayoutPanel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).BeginInit();
            this.rootLayout.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.pnlOriginalCard.SuspendLayout();
            this.originalCardLayout.SuspendLayout();
            this.pnlProcessedCard.SuspendLayout();
            this.processedCardLayout.SuspendLayout();
            this.pnlInfoCard.SuspendLayout();
            this.infoCardLayout.SuspendLayout();
            this.infoFormLayout.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlQueryCard.SuspendLayout();
            this.queryLayout.SuspendLayout();
            this.pnlRecordCard.SuspendLayout();
            this.statsLayout.SuspendLayout();
            this.SuspendLayout();

            //
            // rootLayout
            //
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.pnlHeader, 0, 0);
            this.rootLayout.Controls.Add(this.mainLayout, 0, 1);
            this.rootLayout.Controls.Add(this.pnlQueryCard, 0, 2);
            this.rootLayout.Controls.Add(this.pnlRecordCard, 0, 3);
            this.rootLayout.Controls.Add(this.statsLayout, 0, 4);
            this.rootLayout.Controls.Add(this.lblStatistics, 0, 5);
            this.rootLayout.Dock = DockStyle.Fill;
            this.rootLayout.Location = new Point(0, 0);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.RowCount = 6;
            this.rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            this.rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 310F));
            this.rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            this.rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            this.rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            this.rootLayout.Size = new Size(1164, 701);
            this.rootLayout.TabIndex = 0;

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.lblTitleMain);
            this.pnlHeader.Controls.Add(this.lblSubTitle);
            this.pnlHeader.Controls.Add(this.lblFeatures);
            this.pnlHeader.Dock = DockStyle.Fill;
            this.pnlHeader.Location = new Point(3, 3);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1158, 52);
            this.pnlHeader.TabIndex = 0;

            //
            // lblTitleMain
            //
            this.lblTitleMain.AutoSize = true;
            this.lblTitleMain.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            this.lblTitleMain.ForeColor = Color.FromArgb(17, 24, 39);
            this.lblTitleMain.Location = new Point(20, 10);
            this.lblTitleMain.Name = "lblTitleMain";
            this.lblTitleMain.Size = new Size(233, 32);
            this.lblTitleMain.TabIndex = 0;
            this.lblTitleMain.Text = "CourseScan Pro";

            //
            // lblSubTitle
            //
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new Font("Microsoft YaHei UI", 10F);
            this.lblSubTitle.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblSubTitle.Location = new Point(260, 18);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new Size(190, 20);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "课程资料智能扫描归档工具";

            //
            // lblFeatures
            //
            this.lblFeatures.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblFeatures.AutoSize = true;
            this.lblFeatures.Font = new Font("Microsoft YaHei UI", 9F);
            this.lblFeatures.ForeColor = Color.FromArgb(156, 163, 175);
            this.lblFeatures.Location = new Point(900, 20);
            this.lblFeatures.Name = "lblFeatures";
            this.lblFeatures.Size = new Size(240, 17);
            this.lblFeatures.TabIndex = 2;
            this.lblFeatures.Text = "图像增强 / 资料归档 / 查询管理";

            //
            // mainLayout
            //
            this.mainLayout.ColumnCount = 3;
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            this.mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            this.mainLayout.Controls.Add(this.pnlOriginalCard, 0, 0);
            this.mainLayout.Controls.Add(this.pnlProcessedCard, 1, 0);
            this.mainLayout.Controls.Add(this.pnlInfoCard, 2, 0);
            this.mainLayout.Dock = DockStyle.Fill;
            this.mainLayout.Location = new Point(3, 61);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.mainLayout.Size = new Size(1158, 304);
            this.mainLayout.TabIndex = 1;

            //
            // pnlOriginalCard
            //
            this.pnlOriginalCard.BackColor = Color.White;
            this.pnlOriginalCard.Controls.Add(this.originalCardLayout);
            this.pnlOriginalCard.Dock = DockStyle.Fill;
            this.pnlOriginalCard.Location = new Point(10, 10);
            this.pnlOriginalCard.Margin = new Padding(10);
            this.pnlOriginalCard.Name = "pnlOriginalCard";
            this.pnlOriginalCard.Padding = new Padding(10);
            this.pnlOriginalCard.Size = new Size(362, 284);
            this.pnlOriginalCard.TabIndex = 0;

            //
            // originalCardLayout
            //
            this.originalCardLayout.ColumnCount = 1;
            this.originalCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.originalCardLayout.Controls.Add(this.lblOriginalTitle, 0, 0);
            this.originalCardLayout.Controls.Add(this.picOriginal, 0, 1);
            this.originalCardLayout.Controls.Add(this.pnlOriginalButtons, 0, 2);
            this.originalCardLayout.Dock = DockStyle.Fill;
            this.originalCardLayout.Location = new Point(10, 10);
            this.originalCardLayout.Name = "originalCardLayout";
            this.originalCardLayout.RowCount = 3;
            this.originalCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            this.originalCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.originalCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.originalCardLayout.Size = new Size(342, 264);
            this.originalCardLayout.TabIndex = 0;

            //
            // lblOriginalTitle
            //
            this.lblOriginalTitle.AutoSize = true;
            this.lblOriginalTitle.Dock = DockStyle.Fill;
            this.lblOriginalTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.lblOriginalTitle.Location = new Point(3, 0);
            this.lblOriginalTitle.Name = "lblOriginalTitle";
            this.lblOriginalTitle.Size = new Size(336, 25);
            this.lblOriginalTitle.TabIndex = 0;
            this.lblOriginalTitle.Text = "原图预览";
            this.lblOriginalTitle.TextAlign = ContentAlignment.MiddleLeft;

            //
            // picOriginal
            //
            this.picOriginal.BackColor = Color.White;
            this.picOriginal.BorderStyle = BorderStyle.FixedSingle;
            this.picOriginal.Dock = DockStyle.Fill;
            this.picOriginal.Location = new Point(3, 28);
            this.picOriginal.Name = "picOriginal";
            this.picOriginal.Size = new Size(336, 191);
            this.picOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            this.picOriginal.TabIndex = 1;
            this.picOriginal.TabStop = false;

            //
            // pnlOriginalButtons
            //
            this.pnlOriginalButtons.Controls.Add(this.btnImport);
            this.pnlOriginalButtons.Controls.Add(this.btnOpenOriginal);
            this.pnlOriginalButtons.Dock = DockStyle.Fill;
            this.pnlOriginalButtons.Location = new Point(3, 225);
            this.pnlOriginalButtons.Name = "pnlOriginalButtons";
            this.pnlOriginalButtons.Size = new Size(336, 36);
            this.pnlOriginalButtons.TabIndex = 2;

            //
            // btnImport
            //
            this.btnImport.Location = new Point(0, 2);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new Size(130, 32);
            this.btnImport.TabIndex = 0;
            this.btnImport.Text = "导入图片";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Click += new EventHandler(this.btnImport_Click);

            //
            // btnOpenOriginal
            //
            this.btnOpenOriginal.Location = new Point(140, 2);
            this.btnOpenOriginal.Name = "btnOpenOriginal";
            this.btnOpenOriginal.Size = new Size(130, 32);
            this.btnOpenOriginal.TabIndex = 1;
            this.btnOpenOriginal.Text = "打开原图";
            this.btnOpenOriginal.UseVisualStyleBackColor = false;
            this.btnOpenOriginal.Click += new EventHandler(this.btnOpenOriginal_Click);

            //
            // pnlProcessedCard
            //
            this.pnlProcessedCard.BackColor = Color.White;
            this.pnlProcessedCard.Controls.Add(this.processedCardLayout);
            this.pnlProcessedCard.Dock = DockStyle.Fill;
            this.pnlProcessedCard.Location = new Point(382, 10);
            this.pnlProcessedCard.Margin = new Padding(10);
            this.pnlProcessedCard.Name = "pnlProcessedCard";
            this.pnlProcessedCard.Padding = new Padding(10);
            this.pnlProcessedCard.Size = new Size(362, 284);
            this.pnlProcessedCard.TabIndex = 1;

            //
            // processedCardLayout
            //
            this.processedCardLayout.ColumnCount = 1;
            this.processedCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.processedCardLayout.Controls.Add(this.lblProcessedTitle, 0, 0);
            this.processedCardLayout.Controls.Add(this.picProcessed, 0, 1);
            this.processedCardLayout.Controls.Add(this.pnlProcessedButtons, 0, 2);
            this.processedCardLayout.Dock = DockStyle.Fill;
            this.processedCardLayout.Location = new Point(10, 10);
            this.processedCardLayout.Name = "processedCardLayout";
            this.processedCardLayout.RowCount = 3;
            this.processedCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            this.processedCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.processedCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.processedCardLayout.Size = new Size(342, 264);
            this.processedCardLayout.TabIndex = 0;

            //
            // lblProcessedTitle
            //
            this.lblProcessedTitle.AutoSize = true;
            this.lblProcessedTitle.Dock = DockStyle.Fill;
            this.lblProcessedTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.lblProcessedTitle.Location = new Point(3, 0);
            this.lblProcessedTitle.Name = "lblProcessedTitle";
            this.lblProcessedTitle.Size = new Size(336, 25);
            this.lblProcessedTitle.TabIndex = 0;
            this.lblProcessedTitle.Text = "处理效果";
            this.lblProcessedTitle.TextAlign = ContentAlignment.MiddleLeft;

            //
            // picProcessed
            //
            this.picProcessed.BackColor = Color.White;
            this.picProcessed.BorderStyle = BorderStyle.FixedSingle;
            this.picProcessed.Dock = DockStyle.Fill;
            this.picProcessed.Location = new Point(3, 28);
            this.picProcessed.Name = "picProcessed";
            this.picProcessed.Size = new Size(336, 191);
            this.picProcessed.SizeMode = PictureBoxSizeMode.Zoom;
            this.picProcessed.TabIndex = 1;
            this.picProcessed.TabStop = false;

            //
            // pnlProcessedButtons
            //
            this.pnlProcessedButtons.Controls.Add(this.btnApplyProcess);
            this.pnlProcessedButtons.Controls.Add(this.btnOpenProcessed);
            this.pnlProcessedButtons.Dock = DockStyle.Fill;
            this.pnlProcessedButtons.Location = new Point(3, 225);
            this.pnlProcessedButtons.Name = "pnlProcessedButtons";
            this.pnlProcessedButtons.Size = new Size(336, 36);
            this.pnlProcessedButtons.TabIndex = 2;

            //
            // btnApplyProcess
            //
            this.btnApplyProcess.Location = new Point(0, 2);
            this.btnApplyProcess.Name = "btnApplyProcess";
            this.btnApplyProcess.Size = new Size(130, 32);
            this.btnApplyProcess.TabIndex = 0;
            this.btnApplyProcess.Text = "应用处理";
            this.btnApplyProcess.UseVisualStyleBackColor = false;
            this.btnApplyProcess.Click += new EventHandler(this.btnApplyProcess_Click);

            //
            // btnOpenProcessed
            //
            this.btnOpenProcessed.Location = new Point(140, 2);
            this.btnOpenProcessed.Name = "btnOpenProcessed";
            this.btnOpenProcessed.Size = new Size(130, 32);
            this.btnOpenProcessed.TabIndex = 1;
            this.btnOpenProcessed.Text = "打开处理图";
            this.btnOpenProcessed.UseVisualStyleBackColor = false;
            this.btnOpenProcessed.Click += new EventHandler(this.btnOpenProcessed_Click);

            //
            // pnlInfoCard
            //
            this.pnlInfoCard.BackColor = Color.White;
            this.pnlInfoCard.Controls.Add(this.infoCardLayout);
            this.pnlInfoCard.Dock = DockStyle.Fill;
            this.pnlInfoCard.Location = new Point(754, 10);
            this.pnlInfoCard.Margin = new Padding(10);
            this.pnlInfoCard.Name = "pnlInfoCard";
            this.pnlInfoCard.Padding = new Padding(10);
            this.pnlInfoCard.Size = new Size(394, 284);
            this.pnlInfoCard.TabIndex = 2;

            //
            // infoCardLayout
            //
            this.infoCardLayout.ColumnCount = 1;
            this.infoCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.infoCardLayout.Controls.Add(this.lblInfoTitle, 0, 0);
            this.infoCardLayout.Controls.Add(this.infoFormLayout, 0, 1);
            this.infoCardLayout.Controls.Add(this.pnlButtons, 0, 2);
            this.infoCardLayout.Dock = DockStyle.Fill;
            this.infoCardLayout.Location = new Point(10, 10);
            this.infoCardLayout.Name = "infoCardLayout";
            this.infoCardLayout.RowCount = 3;
            this.infoCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            this.infoCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.infoCardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            this.infoCardLayout.Size = new Size(374, 264);
            this.infoCardLayout.TabIndex = 0;

            //
            // lblInfoTitle
            //
            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.Dock = DockStyle.Fill;
            this.lblInfoTitle.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            this.lblInfoTitle.Location = new Point(3, 0);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.Size = new Size(368, 25);
            this.lblInfoTitle.TabIndex = 0;
            this.lblInfoTitle.Text = "资料信息";
            this.lblInfoTitle.TextAlign = ContentAlignment.MiddleLeft;

            //
            // infoFormLayout
            //
            this.infoFormLayout.ColumnCount = 2;
            this.infoFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            this.infoFormLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.infoFormLayout.Controls.Add(this.lblCourseName, 0, 0);
            this.infoFormLayout.Controls.Add(this.txtCourseName, 1, 0);
            this.infoFormLayout.Controls.Add(this.lblTitle, 0, 1);
            this.infoFormLayout.Controls.Add(this.txtTitle, 1, 1);
            this.infoFormLayout.Controls.Add(this.lblTags, 0, 2);
            this.infoFormLayout.Controls.Add(this.txtTags, 1, 2);
            this.infoFormLayout.Controls.Add(this.lblNotes, 0, 3);
            this.infoFormLayout.Controls.Add(this.txtNotes, 1, 3);
            this.infoFormLayout.Controls.Add(this.lblProcessMode, 0, 4);
            this.infoFormLayout.Controls.Add(this.cmbProcessMode, 1, 4);
            this.infoFormLayout.Dock = DockStyle.Fill;
            this.infoFormLayout.Location = new Point(3, 28);
            this.infoFormLayout.Name = "infoFormLayout";
            this.infoFormLayout.RowCount = 5;
            this.infoFormLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.infoFormLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.infoFormLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.infoFormLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.infoFormLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.infoFormLayout.Size = new Size(368, 191);
            this.infoFormLayout.TabIndex = 1;

            //
            // lblCourseName
            //
            this.lblCourseName.Dock = DockStyle.Fill;
            this.lblCourseName.Location = new Point(3, 3);
            this.lblCourseName.Name = "lblCourseName";
            this.lblCourseName.Size = new Size(69, 24);
            this.lblCourseName.TabIndex = 0;
            this.lblCourseName.Text = "课程名称 *";
            this.lblCourseName.TextAlign = ContentAlignment.MiddleLeft;

            //
            // txtCourseName
            //
            this.txtCourseName.Dock = DockStyle.Fill;
            this.txtCourseName.Location = new Point(78, 3);
            this.txtCourseName.Name = "txtCourseName";
            this.txtCourseName.Size = new Size(287, 23);
            this.txtCourseName.TabIndex = 1;

            //
            // lblTitle
            //
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Location = new Point(3, 33);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(69, 24);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "资料标题 *";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            //
            // txtTitle
            //
            this.txtTitle.Dock = DockStyle.Fill;
            this.txtTitle.Location = new Point(78, 33);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new Size(287, 23);
            this.txtTitle.TabIndex = 3;

            //
            // lblTags
            //
            this.lblTags.Dock = DockStyle.Fill;
            this.lblTags.Location = new Point(3, 63);
            this.lblTags.Name = "lblTags";
            this.lblTags.Size = new Size(69, 24);
            this.lblTags.TabIndex = 4;
            this.lblTags.Text = "标    签";
            this.lblTags.TextAlign = ContentAlignment.MiddleLeft;

            //
            // txtTags
            //
            this.txtTags.Dock = DockStyle.Fill;
            this.txtTags.Location = new Point(78, 63);
            this.txtTags.Name = "txtTags";
            this.txtTags.Size = new Size(287, 23);
            this.txtTags.TabIndex = 5;

            //
            // lblNotes
            //
            this.lblNotes.Dock = DockStyle.Fill;
            this.lblNotes.Location = new Point(3, 93);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new Size(69, 24);
            this.lblNotes.TabIndex = 6;
            this.lblNotes.Text = "备    注";
            this.lblNotes.TextAlign = ContentAlignment.TopLeft;

            //
            // txtNotes
            //
            this.txtNotes.Dock = DockStyle.Fill;
            this.txtNotes.Location = new Point(78, 93);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new Size(287, 68);
            this.txtNotes.TabIndex = 7;

            //
            // lblProcessMode
            //
            this.lblProcessMode.Dock = DockStyle.Fill;
            this.lblProcessMode.Location = new Point(3, 164);
            this.lblProcessMode.Name = "lblProcessMode";
            this.lblProcessMode.Size = new Size(69, 24);
            this.lblProcessMode.TabIndex = 8;
            this.lblProcessMode.Text = "处理方式";
            this.lblProcessMode.TextAlign = ContentAlignment.MiddleLeft;

            //
            // cmbProcessMode
            //
            this.cmbProcessMode.Dock = DockStyle.Fill;
            this.cmbProcessMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbProcessMode.Location = new Point(78, 164);
            this.cmbProcessMode.Name = "cmbProcessMode";
            this.cmbProcessMode.Size = new Size(287, 25);
            this.cmbProcessMode.TabIndex = 9;

            //
            // pnlButtons
            //
            this.pnlButtons.Controls.Add(this.btnSaveArchive);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Dock = DockStyle.Fill;
            this.pnlButtons.Location = new Point(3, 225);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new Size(368, 36);
            this.pnlButtons.TabIndex = 2;

            //
            // btnSaveArchive
            //
            this.btnSaveArchive.Location = new Point(0, 2);
            this.btnSaveArchive.Name = "btnSaveArchive";
            this.btnSaveArchive.Size = new Size(130, 32);
            this.btnSaveArchive.TabIndex = 0;
            this.btnSaveArchive.Text = "保存归档";
            this.btnSaveArchive.UseVisualStyleBackColor = false;
            this.btnSaveArchive.Click += new EventHandler(this.btnSaveArchive_Click);

            //
            // btnDelete
            //
            this.btnDelete.Location = new Point(140, 2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(130, 32);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "删除记录";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            //
            // pnlQueryCard
            //
            this.pnlQueryCard.BackColor = Color.White;
            this.pnlQueryCard.Controls.Add(this.queryLayout);
            this.pnlQueryCard.Dock = DockStyle.Fill;
            this.pnlQueryCard.Location = new Point(3, 371);
            this.pnlQueryCard.Margin = new Padding(3, 0, 3, 3);
            this.pnlQueryCard.Name = "pnlQueryCard";
            this.pnlQueryCard.Padding = new Padding(10);
            this.pnlQueryCard.Size = new Size(1158, 64);
            this.pnlQueryCard.TabIndex = 2;

            //
            // queryLayout
            //
            this.queryLayout.Controls.Add(this.lblFilterCourse);
            this.queryLayout.Controls.Add(this.txtFilterCourse);
            this.queryLayout.Controls.Add(this.lblFilterTag);
            this.queryLayout.Controls.Add(this.txtFilterTag);
            this.queryLayout.Controls.Add(this.lblFilterProcessMode);
            this.queryLayout.Controls.Add(this.cmbFilterProcessMode);
            this.queryLayout.Controls.Add(this.btnSearch);
            this.queryLayout.Controls.Add(this.btnReset);
            this.queryLayout.Dock = DockStyle.Fill;
            this.queryLayout.FlowDirection = FlowDirection.LeftToRight;
            this.queryLayout.Location = new Point(10, 10);
            this.queryLayout.Name = "queryLayout";
            this.queryLayout.Size = new Size(1138, 44);
            this.queryLayout.TabIndex = 0;
            this.queryLayout.WrapContents = false;
            this.queryLayout.PerformLayout();

            //
            // lblFilterCourse
            //
            this.lblFilterCourse.AutoSize = true;
            this.lblFilterCourse.Dock = DockStyle.Left;
            this.lblFilterCourse.Location = new Point(3, 10);
            this.lblFilterCourse.Margin = new Padding(3, 10, 3, 0);
            this.lblFilterCourse.Name = "lblFilterCourse";
            this.lblFilterCourse.Size = new Size(65, 17);
            this.lblFilterCourse.TabIndex = 0;
            this.lblFilterCourse.Text = "课程筛选";
            this.lblFilterCourse.TextAlign = ContentAlignment.MiddleLeft;

            //
            // txtFilterCourse
            //
            this.txtFilterCourse.Location = new Point(74, 8);
            this.txtFilterCourse.Margin = new Padding(3, 8, 15, 3);
            this.txtFilterCourse.Name = "txtFilterCourse";
            this.txtFilterCourse.Size = new Size(150, 23);
            this.txtFilterCourse.TabIndex = 1;

            //
            // lblFilterTag
            //
            this.lblFilterTag.AutoSize = true;
            this.lblFilterTag.Dock = DockStyle.Left;
            this.lblFilterTag.Location = new Point(242, 10);
            this.lblFilterTag.Margin = new Padding(3, 10, 3, 0);
            this.lblFilterTag.Name = "lblFilterTag";
            this.lblFilterTag.Size = new Size(65, 17);
            this.lblFilterTag.TabIndex = 2;
            this.lblFilterTag.Text = "标签筛选";
            this.lblFilterTag.TextAlign = ContentAlignment.MiddleLeft;

            //
            // txtFilterTag
            //
            this.txtFilterTag.Location = new Point(313, 8);
            this.txtFilterTag.Margin = new Padding(3, 8, 15, 3);
            this.txtFilterTag.Name = "txtFilterTag";
            this.txtFilterTag.Size = new Size(150, 23);
            this.txtFilterTag.TabIndex = 3;

            //
            // lblFilterProcessMode
            //
            this.lblFilterProcessMode.AutoSize = true;
            this.lblFilterProcessMode.Dock = DockStyle.Left;
            this.lblFilterProcessMode.Location = new Point(481, 10);
            this.lblFilterProcessMode.Margin = new Padding(3, 10, 3, 0);
            this.lblFilterProcessMode.Name = "lblFilterProcessMode";
            this.lblFilterProcessMode.Size = new Size(65, 17);
            this.lblFilterProcessMode.TabIndex = 4;
            this.lblFilterProcessMode.Text = "处理方式";
            this.lblFilterProcessMode.TextAlign = ContentAlignment.MiddleLeft;

            //
            // cmbFilterProcessMode
            //
            this.cmbFilterProcessMode.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFilterProcessMode.Location = new Point(552, 8);
            this.cmbFilterProcessMode.Margin = new Padding(3, 8, 15, 3);
            this.cmbFilterProcessMode.Name = "cmbFilterProcessMode";
            this.cmbFilterProcessMode.Size = new Size(150, 25);
            this.cmbFilterProcessMode.TabIndex = 5;

            //
            // btnSearch
            //
            this.btnSearch.Location = new Point(720, 8);
            this.btnSearch.Margin = new Padding(3, 8, 8, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new Size(90, 28);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "查询";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new EventHandler(this.btnSearch_Click);

            //
            // btnReset
            //
            this.btnReset.Location = new Point(818, 8);
            this.btnReset.Margin = new Padding(3, 8, 3, 3);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new Size(90, 28);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "重置";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new EventHandler(this.btnReset_Click);

            //
            // pnlRecordCard
            //
            this.pnlRecordCard.BackColor = Color.White;
            this.pnlRecordCard.Controls.Add(this.dgvDocuments);
            this.pnlRecordCard.Dock = DockStyle.Fill;
            this.pnlRecordCard.Location = new Point(3, 441);
            this.pnlRecordCard.Margin = new Padding(3, 3, 3, 3);
            this.pnlRecordCard.Name = "pnlRecordCard";
            this.pnlRecordCard.Padding = new Padding(10);
            this.pnlRecordCard.Size = new Size(1158, 207);
            this.pnlRecordCard.TabIndex = 3;

            //
            // dgvDocuments
            //
            this.dgvDocuments.AllowUserToAddRows = false;
            this.dgvDocuments.AllowUserToDeleteRows = false;
            this.dgvDocuments.BackgroundColor = Color.White;
            this.dgvDocuments.BorderStyle = BorderStyle.FixedSingle;
            this.dgvDocuments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDocuments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgvDocuments.ColumnHeadersHeight = 36;
            this.dgvDocuments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDocuments.Dock = DockStyle.Fill;
            this.dgvDocuments.EnableHeadersVisualStyles = false;
            this.dgvDocuments.Location = new Point(10, 10);
            this.dgvDocuments.MultiSelect = false;
            this.dgvDocuments.Name = "dgvDocuments";
            this.dgvDocuments.ReadOnly = true;
            this.dgvDocuments.RowHeadersVisible = false;
            this.dgvDocuments.RowTemplate.Height = 32;
            this.dgvDocuments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDocuments.Size = new Size(1138, 187);
            this.dgvDocuments.TabIndex = 0;
            this.dgvDocuments.CellClick += new DataGridViewCellEventHandler(this.dgvDocuments_CellClick);

            //
            // statsLayout
            //
            this.statsLayout.ColumnCount = 4;
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.statsLayout.Controls.Add(this.lblStatTotal, 0, 0);
            this.statsLayout.Controls.Add(this.lblStatTotalValue, 0, 1);
            this.statsLayout.Controls.Add(this.lblStatToday, 1, 0);
            this.statsLayout.Controls.Add(this.lblStatTodayValue, 1, 1);
            this.statsLayout.Controls.Add(this.lblStatFiltered, 2, 0);
            this.statsLayout.Controls.Add(this.lblStatFilteredValue, 2, 1);
            this.statsLayout.Controls.Add(this.lblStatMode, 3, 0);
            this.statsLayout.Controls.Add(this.lblStatModeValue, 3, 1);
            this.statsLayout.Dock = DockStyle.Fill;
            this.statsLayout.Location = new Point(3, 654);
            this.statsLayout.Name = "statsLayout";
            this.statsLayout.RowCount = 2;
            this.statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            this.statsLayout.Size = new Size(1158, 44);
            this.statsLayout.TabIndex = 4;

            //
            // lblStatTotal
            //
            this.lblStatTotal.Dock = DockStyle.Fill;
            this.lblStatTotal.Font = new Font("Microsoft YaHei UI", 8F);
            this.lblStatTotal.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblStatTotal.Location = new Point(3, 3);
            this.lblStatTotal.Margin = new Padding(3);
            this.lblStatTotal.Name = "lblStatTotal";
            this.lblStatTotal.Size = new Size(283, 16);
            this.lblStatTotal.TabIndex = 0;
            this.lblStatTotal.Text = "资料总数";
            this.lblStatTotal.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatTotalValue
            //
            this.lblStatTotalValue.Dock = DockStyle.Fill;
            this.lblStatTotalValue.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            this.lblStatTotalValue.ForeColor = Color.FromArgb(37, 99, 235);
            this.lblStatTotalValue.Location = new Point(3, 25);
            this.lblStatTotalValue.Margin = new Padding(3);
            this.lblStatTotalValue.Name = "lblStatTotalValue";
            this.lblStatTotalValue.Size = new Size(283, 16);
            this.lblStatTotalValue.TabIndex = 1;
            this.lblStatTotalValue.Text = "0";
            this.lblStatTotalValue.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatToday
            //
            this.lblStatToday.Dock = DockStyle.Fill;
            this.lblStatToday.Font = new Font("Microsoft YaHei UI", 8F);
            this.lblStatToday.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblStatToday.Location = new Point(292, 3);
            this.lblStatToday.Margin = new Padding(3);
            this.lblStatToday.Name = "lblStatToday";
            this.lblStatToday.Size = new Size(283, 16);
            this.lblStatToday.TabIndex = 2;
            this.lblStatToday.Text = "今日新增";
            this.lblStatToday.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatTodayValue
            //
            this.lblStatTodayValue.Dock = DockStyle.Fill;
            this.lblStatTodayValue.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            this.lblStatTodayValue.ForeColor = Color.FromArgb(22, 163, 74);
            this.lblStatTodayValue.Location = new Point(292, 25);
            this.lblStatTodayValue.Margin = new Padding(3);
            this.lblStatTodayValue.Name = "lblStatTodayValue";
            this.lblStatTodayValue.Size = new Size(283, 16);
            this.lblStatTodayValue.TabIndex = 3;
            this.lblStatTodayValue.Text = "0";
            this.lblStatTodayValue.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatFiltered
            //
            this.lblStatFiltered.Dock = DockStyle.Fill;
            this.lblStatFiltered.Font = new Font("Microsoft YaHei UI", 8F);
            this.lblStatFiltered.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblStatFiltered.Location = new Point(581, 3);
            this.lblStatFiltered.Margin = new Padding(3);
            this.lblStatFiltered.Name = "lblStatFiltered";
            this.lblStatFiltered.Size = new Size(283, 16);
            this.lblStatFiltered.TabIndex = 4;
            this.lblStatFiltered.Text = "当前结果";
            this.lblStatFiltered.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatFilteredValue
            //
            this.lblStatFilteredValue.Dock = DockStyle.Fill;
            this.lblStatFilteredValue.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            this.lblStatFilteredValue.ForeColor = Color.FromArgb(217, 119, 6);
            this.lblStatFilteredValue.Location = new Point(581, 25);
            this.lblStatFilteredValue.Margin = new Padding(3);
            this.lblStatFilteredValue.Name = "lblStatFilteredValue";
            this.lblStatFilteredValue.Size = new Size(283, 16);
            this.lblStatFilteredValue.TabIndex = 5;
            this.lblStatFilteredValue.Text = "0";
            this.lblStatFilteredValue.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatMode
            //
            this.lblStatMode.Dock = DockStyle.Fill;
            this.lblStatMode.Font = new Font("Microsoft YaHei UI", 8F);
            this.lblStatMode.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblStatMode.Location = new Point(870, 3);
            this.lblStatMode.Margin = new Padding(3);
            this.lblStatMode.Name = "lblStatMode";
            this.lblStatMode.Size = new Size(285, 16);
            this.lblStatMode.TabIndex = 6;
            this.lblStatMode.Text = "当前处理";
            this.lblStatMode.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatModeValue
            //
            this.lblStatModeValue.Dock = DockStyle.Fill;
            this.lblStatModeValue.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            this.lblStatModeValue.ForeColor = Color.FromArgb(107, 114, 128);
            this.lblStatModeValue.Location = new Point(870, 25);
            this.lblStatModeValue.Margin = new Padding(3);
            this.lblStatModeValue.Name = "lblStatModeValue";
            this.lblStatModeValue.Size = new Size(285, 16);
            this.lblStatModeValue.TabIndex = 7;
            this.lblStatModeValue.Text = "Original";
            this.lblStatModeValue.TextAlign = ContentAlignment.MiddleCenter;

            //
            // lblStatistics
            //
            this.lblStatistics.Location = new Point(0, 0);
            this.lblStatistics.Name = "lblStatistics";
            this.lblStatistics.Size = new Size(10, 10);
            this.lblStatistics.TabIndex = 99;
            this.lblStatistics.Visible = false;

            //
            // MainForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(1180, 720);
            this.Controls.Add(this.rootLayout);
            this.Font = new Font("Microsoft YaHei UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new Size(1000, 600);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "CourseScan Pro - 课程资料智能扫描归档工具";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).EndInit();
            this.rootLayout.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.mainLayout.ResumeLayout(false);
            this.pnlOriginalCard.ResumeLayout(false);
            this.originalCardLayout.ResumeLayout(false);
            this.originalCardLayout.PerformLayout();
            this.pnlOriginalButtons.ResumeLayout(false);
            this.pnlProcessedCard.ResumeLayout(false);
            this.processedCardLayout.ResumeLayout(false);
            this.processedCardLayout.PerformLayout();
            this.pnlProcessedButtons.ResumeLayout(false);
            this.pnlInfoCard.ResumeLayout(false);
            this.infoCardLayout.ResumeLayout(false);
            this.infoCardLayout.PerformLayout();
            this.infoFormLayout.ResumeLayout(false);
            this.infoFormLayout.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.pnlQueryCard.ResumeLayout(false);
            this.queryLayout.ResumeLayout(false);
            this.queryLayout.PerformLayout();
            this.pnlRecordCard.ResumeLayout(false);
            this.statsLayout.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private Panel pnlHeader;
        private Label lblTitleMain;
        private Label lblSubTitle;
        private Label lblFeatures;
        private TableLayoutPanel mainLayout;
        private Panel pnlOriginalCard;
        private TableLayoutPanel originalCardLayout;
        private Label lblOriginalTitle;
        private PictureBox picOriginal;
        private Panel pnlOriginalButtons;
        private Button btnImport;
        private Button btnOpenOriginal;
        private Panel pnlProcessedCard;
        private TableLayoutPanel processedCardLayout;
        private Label lblProcessedTitle;
        private PictureBox picProcessed;
        private Panel pnlProcessedButtons;
        private Button btnApplyProcess;
        private Button btnOpenProcessed;
        private Panel pnlInfoCard;
        private TableLayoutPanel infoCardLayout;
        private Label lblInfoTitle;
        private TableLayoutPanel infoFormLayout;
        private Label lblCourseName;
        private TextBox txtCourseName;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblTags;
        private TextBox txtTags;
        private Label lblNotes;
        private TextBox txtNotes;
        private Label lblProcessMode;
        private ComboBox cmbProcessMode;
        private FlowLayoutPanel pnlButtons;
        private Button btnSaveArchive;
        private Button btnDelete;
        private Panel pnlQueryCard;
        private FlowLayoutPanel queryLayout;
        private Label lblFilterCourse;
        private TextBox txtFilterCourse;
        private Label lblFilterTag;
        private TextBox txtFilterTag;
        private Label lblFilterProcessMode;
        private ComboBox cmbFilterProcessMode;
        private Button btnSearch;
        private Button btnReset;
        private Panel pnlRecordCard;
        private DataGridView dgvDocuments;
        private TableLayoutPanel statsLayout;
        private Label lblStatTotal;
        private Label lblStatTotalValue;
        private Label lblStatToday;
        private Label lblStatTodayValue;
        private Label lblStatFiltered;
        private Label lblStatFilteredValue;
        private Label lblStatMode;
        private Label lblStatModeValue;
        private Label lblStatistics;
    }
}
