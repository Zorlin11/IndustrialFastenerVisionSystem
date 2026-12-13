namespace IndustrialFastenerVisionSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            btnLoadImage = new Button();
            btnAutoRotate = new Button();
            mainLayout = new TableLayoutPanel();
            headerPanel = new TableLayoutPanel();
            titleLable = new Label();
            actionPanel = new FlowLayoutPanel();
            mainContentLayout = new TableLayoutPanel();
            imageTabs = new TabControl();
            result = new TabPage();
            pictureBoxRotated = new PictureBox();
            pictureBox1 = new PictureBox();
            tabPage5 = new TabPage();
            lblShaftProfileTitle = new Label();
            lblWidthProfileTitle = new Label();
            lblContourTitle = new Label();
            lblBinaryTitle = new Label();
            pictureBoxProfile = new PictureBox();
            pictureBoxWidthProfile = new PictureBox();
            pictureBoxContour = new PictureBox();
            pictureBoxBinary = new PictureBox();
            connection = new TabPage();
            grpPlcRegisters = new GroupBox();
            btnReadPlcRegisters = new Button();
            dgvPlcRegisters = new DataGridView();
            colAddress = new DataGridViewTextBoxColumn();
            colFunction = new DataGridViewTextBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colUpdateTime = new DataGridViewTextBoxColumn();
            grpCommunicationLog = new GroupBox();
            btnClearCommunicationLog = new Button();
            rtbCommunicationLog = new RichTextBox();
            grpPlcConnection = new GroupBox();
            lblPlcConnectionStatus = new Label();
            btnPlcDisconnect = new Button();
            btnPlcConnect = new Button();
            txtPlcSlaveId = new TextBox();
            lblPlcSlaveId = new Label();
            txtPlcPort = new TextBox();
            lblPlcPort = new Label();
            txtPlcIp = new TextBox();
            lblPlcIp = new Label();
            logs = new TabPage();
            dgvHistoryRecords = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colImageName = new DataGridViewTextBoxColumn();
            colInspectionTime = new DataGridViewTextBoxColumn();
            colDefectType = new DataGridViewTextBoxColumn();
            colAngle = new DataGridViewTextBoxColumn();
            colTotalLength = new DataGridViewTextBoxColumn();
            colHeadWidth = new DataGridViewTextBoxColumn();
            colShaftWidth = new DataGridViewTextBoxColumn();
            infoPanel = new Panel();
            panelInspectionResult = new Panel();
            lblHeadContamination = new Label();
            lblShaftContamination = new Label();
            lblDatabaseStatus = new Label();
            lblDatabaseTitle = new Label();
            lblHeadDefect = new Label();
            lblShaftDefect = new Label();
            lblGeometryResult = new Label();
            lblDefectTitle = new Label();
            lblDimensions = new Label();
            lblDimensionsTitle = new Label();
            lblCenterAxis = new Label();
            lblFinalResult = new Label();
            statusStripMain = new StatusStrip();
            lblSystemStatusBar = new ToolStripStatusLabel();
            lblPlcStatusBar = new ToolStripStatusLabel();
            lblInspectionStatusBar = new ToolStripStatusLabel();
            lblDateTimeBar = new ToolStripStatusLabel();
            timerPlcMonitor = new System.Windows.Forms.Timer(components);
            timerStatusClock = new System.Windows.Forms.Timer(components);
            mainLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            actionPanel.SuspendLayout();
            mainContentLayout.SuspendLayout();
            imageTabs.SuspendLayout();
            result.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxRotated).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxWidthProfile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxContour).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBinary).BeginInit();
            connection.SuspendLayout();
            grpPlcRegisters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlcRegisters).BeginInit();
            grpCommunicationLog.SuspendLayout();
            grpPlcConnection.SuspendLayout();
            logs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistoryRecords).BeginInit();
            infoPanel.SuspendLayout();
            panelInspectionResult.SuspendLayout();
            statusStripMain.SuspendLayout();
            SuspendLayout();
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(379, 14);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(134, 47);
            btnLoadImage.TabIndex = 1;
            btnLoadImage.Text = "加载图片";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // btnAutoRotate
            // 
            btnAutoRotate.Location = new Point(521, 17);
            btnAutoRotate.Margin = new Padding(5, 6, 5, 6);
            btnAutoRotate.Name = "btnAutoRotate";
            btnAutoRotate.Size = new Size(134, 47);
            btnAutoRotate.TabIndex = 14;
            btnAutoRotate.Text = "自动检测";
            btnAutoRotate.UseVisualStyleBackColor = true;
            btnAutoRotate.Click += btnAutoRotate_Click;
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(headerPanel, 0, 0);
            mainLayout.Controls.Add(mainContentLayout, 0, 1);
            mainLayout.Controls.Add(statusStripMain, 0, 2);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(11);
            mainLayout.RowCount = 3;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            mainLayout.Size = new Size(1718, 1076);
            mainLayout.TabIndex = 15;
            
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.ColumnCount = 3;
            headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            headerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            headerPanel.Controls.Add(titleLable, 0, 0);
            headerPanel.Controls.Add(actionPanel, 2, 0);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(14, 14);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(13, 6, 13, 6);
            headerPanel.RowCount = 1;
            headerPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerPanel.Size = new Size(1690, 78);
            headerPanel.TabIndex = 0;
            // 
            // titleLable
            // 
            titleLable.AutoSize = true;
            titleLable.Dock = DockStyle.Fill;
            titleLable.Font = new Font("微软雅黑", 16F, FontStyle.Bold, GraphicsUnit.Point, 134);
            titleLable.Location = new Point(16, 6);
            titleLable.Name = "titleLable";
            titleLable.Size = new Size(493, 66);
            titleLable.TabIndex = 0;
            titleLable.Text = "工业紧固件视觉检测系统";
            titleLable.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // actionPanel
            // 
            actionPanel.Controls.Add(btnAutoRotate);
            actionPanel.Controls.Add(btnLoadImage);
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.FlowDirection = FlowDirection.RightToLeft;
            actionPanel.Location = new Point(1014, 9);
            actionPanel.Name = "actionPanel";
            actionPanel.Padding = new Padding(0, 11, 0, 0);
            actionPanel.Size = new Size(660, 60);
            actionPanel.TabIndex = 1;
            // 
            // mainContentLayout
            // 
            mainContentLayout.ColumnCount = 2;
            mainContentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 82.24852F));
            mainContentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.75148F));
            mainContentLayout.Controls.Add(imageTabs, 0, 0);
            mainContentLayout.Controls.Add(infoPanel, 1, 0);
            mainContentLayout.Dock = DockStyle.Fill;
            mainContentLayout.Location = new Point(14, 98);
            mainContentLayout.Name = "mainContentLayout";
            mainContentLayout.RowCount = 1;
            mainContentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainContentLayout.Size = new Size(1690, 932);
            mainContentLayout.TabIndex = 1;
            // 
            // imageTabs
            // 
            imageTabs.Controls.Add(result);
            imageTabs.Controls.Add(tabPage5);
            imageTabs.Controls.Add(connection);
            imageTabs.Controls.Add(logs);
            imageTabs.Dock = DockStyle.Fill;
            imageTabs.Location = new Point(3, 3);
            imageTabs.Name = "imageTabs";
            imageTabs.SelectedIndex = 0;
            imageTabs.Size = new Size(1384, 926);
            imageTabs.TabIndex = 0;
            // 
            // result
            // 
            result.Controls.Add(pictureBoxRotated);
            result.Controls.Add(pictureBox1);
            result.Location = new Point(4, 36);
            result.Name = "result";
            result.Padding = new Padding(3);
            result.Size = new Size(1376, 886);
            result.TabIndex = 0;
            result.Text = "检测结果";
            result.UseVisualStyleBackColor = true;
            // 
            // pictureBoxRotated
            // 
            pictureBoxRotated.BackColor = Color.White;
            pictureBoxRotated.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxRotated.Dock = DockStyle.Fill;
            pictureBoxRotated.Location = new Point(3, 3);
            pictureBoxRotated.Name = "pictureBoxRotated";
            pictureBoxRotated.Size = new Size(1370, 880);
            pictureBoxRotated.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxRotated.TabIndex = 8;
            pictureBoxRotated.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.DimGray;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(99, 90);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // tabPage5
            // 
            tabPage5.BackColor = Color.WhiteSmoke;
            tabPage5.Controls.Add(lblShaftProfileTitle);
            tabPage5.Controls.Add(lblWidthProfileTitle);
            tabPage5.Controls.Add(lblContourTitle);
            tabPage5.Controls.Add(lblBinaryTitle);
            tabPage5.Controls.Add(pictureBoxProfile);
            tabPage5.Controls.Add(pictureBoxWidthProfile);
            tabPage5.Controls.Add(pictureBoxContour);
            tabPage5.Controls.Add(pictureBoxBinary);
            tabPage5.Location = new Point(4, 33);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(1376, 889);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "高级调试";
            // 
            // lblShaftProfileTitle
            // 
            lblShaftProfileTitle.AutoSize = true;
            lblShaftProfileTitle.BackColor = Color.Transparent;
            lblShaftProfileTitle.Font = new Font("微软雅黑", 11F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblShaftProfileTitle.ForeColor = Color.SteelBlue;
            lblShaftProfileTitle.Location = new Point(710, 442);
            lblShaftProfileTitle.Name = "lblShaftProfileTitle";
            lblShaftProfileTitle.Size = new Size(189, 30);
            lblShaftProfileTitle.TabIndex = 26;
            lblShaftProfileTitle.Text = "螺杆表面特征分析";
            // 
            // lblWidthProfileTitle
            // 
            lblWidthProfileTitle.AutoSize = true;
            lblWidthProfileTitle.BackColor = Color.Transparent;
            lblWidthProfileTitle.Font = new Font("微软雅黑", 11F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblWidthProfileTitle.ForeColor = Color.SteelBlue;
            lblWidthProfileTitle.Location = new Point(30, 442);
            lblWidthProfileTitle.Name = "lblWidthProfileTitle";
            lblWidthProfileTitle.Size = new Size(145, 30);
            lblWidthProfileTitle.TabIndex = 25;
            lblWidthProfileTitle.Text = "工件宽度分析";
            // 
            // lblContourTitle
            // 
            lblContourTitle.AutoSize = true;
            lblContourTitle.BackColor = Color.Transparent;
            lblContourTitle.Font = new Font("微软雅黑", 11F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblContourTitle.ForeColor = Color.SteelBlue;
            lblContourTitle.Location = new Point(710, 22);
            lblContourTitle.Name = "lblContourTitle";
            lblContourTitle.Size = new Size(145, 30);
            lblContourTitle.TabIndex = 24;
            lblContourTitle.Text = "工件轮廓提取";
            // 
            // lblBinaryTitle
            // 
            lblBinaryTitle.AutoSize = true;
            lblBinaryTitle.BackColor = Color.Transparent;
            lblBinaryTitle.Font = new Font("微软雅黑", 11F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblBinaryTitle.ForeColor = Color.SteelBlue;
            lblBinaryTitle.Location = new Point(30, 22);
            lblBinaryTitle.Name = "lblBinaryTitle";
            lblBinaryTitle.Size = new Size(123, 30);
            lblBinaryTitle.TabIndex = 23;
            lblBinaryTitle.Text = "二值化图像";
            // 
            // pictureBoxProfile
            // 
            pictureBoxProfile.BackColor = Color.White;
            pictureBoxProfile.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxProfile.Location = new Point(710, 475);
            pictureBoxProfile.Name = "pictureBoxProfile";
            pictureBoxProfile.Size = new Size(640, 360);
            pictureBoxProfile.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxProfile.TabIndex = 22;
            pictureBoxProfile.TabStop = false;
            // 
            // pictureBoxWidthProfile
            // 
            pictureBoxWidthProfile.BackColor = Color.White;
            pictureBoxWidthProfile.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxWidthProfile.Location = new Point(30, 475);
            pictureBoxWidthProfile.Name = "pictureBoxWidthProfile";
            pictureBoxWidthProfile.Size = new Size(640, 360);
            pictureBoxWidthProfile.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxWidthProfile.TabIndex = 21;
            pictureBoxWidthProfile.TabStop = false;
            // 
            // pictureBoxContour
            // 
            pictureBoxContour.BackColor = Color.White;
            pictureBoxContour.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxContour.Location = new Point(710, 55);
            pictureBoxContour.Name = "pictureBoxContour";
            pictureBoxContour.Size = new Size(640, 360);
            pictureBoxContour.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxContour.TabIndex = 20;
            pictureBoxContour.TabStop = false;
            // 
            // pictureBoxBinary
            // 
            pictureBoxBinary.BackColor = Color.White;
            pictureBoxBinary.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxBinary.Location = new Point(30, 55);
            pictureBoxBinary.Name = "pictureBoxBinary";
            pictureBoxBinary.Size = new Size(640, 360);
            pictureBoxBinary.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxBinary.TabIndex = 19;
            pictureBoxBinary.TabStop = false;
            // 
            // connection
            // 
            connection.Controls.Add(grpPlcRegisters);
            connection.Controls.Add(grpCommunicationLog);
            connection.Controls.Add(grpPlcConnection);
            connection.Location = new Point(4, 36);
            connection.Name = "connection";
            connection.Padding = new Padding(3);
            connection.Size = new Size(1376, 886);
            connection.TabIndex = 5;
            connection.Text = "通信状态";
            connection.UseVisualStyleBackColor = true;
            // 
            // grpPlcRegisters
            // 
            grpPlcRegisters.Controls.Add(btnReadPlcRegisters);
            grpPlcRegisters.Controls.Add(dgvPlcRegisters);
            grpPlcRegisters.Location = new Point(6, 209);
            grpPlcRegisters.Name = "grpPlcRegisters";
            grpPlcRegisters.Size = new Size(1360, 342);
            grpPlcRegisters.TabIndex = 1;
            grpPlcRegisters.TabStop = false;
            grpPlcRegisters.Text = "PLC寄存器监控";
            // 
            // btnReadPlcRegisters
            // 
            btnReadPlcRegisters.Location = new Point(1232, 9);
            btnReadPlcRegisters.Name = "btnReadPlcRegisters";
            btnReadPlcRegisters.Size = new Size(125, 40);
            btnReadPlcRegisters.TabIndex = 1;
            btnReadPlcRegisters.Text = "刷新寄存器";
            btnReadPlcRegisters.UseVisualStyleBackColor = true;
            btnReadPlcRegisters.Click += btnReadPlcRegisters_Click;
            // 
            // dgvPlcRegisters
            // 
            dgvPlcRegisters.AllowUserToAddRows = false;
            dgvPlcRegisters.AllowUserToDeleteRows = false;
            dgvPlcRegisters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPlcRegisters.BackgroundColor = Color.White;
            dgvPlcRegisters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPlcRegisters.Columns.AddRange(new DataGridViewColumn[] { colAddress, colFunction, colValue, colDescription, colUpdateTime });
            dgvPlcRegisters.Dock = DockStyle.Bottom;
            dgvPlcRegisters.Location = new Point(3, 55);
            dgvPlcRegisters.MultiSelect = false;
            dgvPlcRegisters.Name = "dgvPlcRegisters";
            dgvPlcRegisters.ReadOnly = true;
            dgvPlcRegisters.RowHeadersVisible = false;
            dgvPlcRegisters.RowHeadersWidth = 62;
            dgvPlcRegisters.Size = new Size(1354, 284);
            dgvPlcRegisters.TabIndex = 0;
            // 
            // colAddress
            // 
            colAddress.HeaderText = "寄存器地址";
            colAddress.MinimumWidth = 8;
            colAddress.Name = "colAddress";
            colAddress.ReadOnly = true;
            // 
            // colFunction
            // 
            colFunction.HeaderText = "功能说明";
            colFunction.MinimumWidth = 8;
            colFunction.Name = "colFunction";
            colFunction.ReadOnly = true;
            // 
            // colValue
            // 
            colValue.HeaderText = "当前数值";
            colValue.MinimumWidth = 8;
            colValue.Name = "colValue";
            colValue.ReadOnly = true;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "状态说明";
            colDescription.MinimumWidth = 8;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            // 
            // colUpdateTime
            // 
            colUpdateTime.HeaderText = "更新时间";
            colUpdateTime.MinimumWidth = 8;
            colUpdateTime.Name = "colUpdateTime";
            colUpdateTime.ReadOnly = true;
            // 
            // grpCommunicationLog
            // 
            grpCommunicationLog.Controls.Add(btnClearCommunicationLog);
            grpCommunicationLog.Controls.Add(rtbCommunicationLog);
            grpCommunicationLog.Location = new Point(9, 557);
            grpCommunicationLog.Name = "grpCommunicationLog";
            grpCommunicationLog.Size = new Size(1360, 323);
            grpCommunicationLog.TabIndex = 1;
            grpCommunicationLog.TabStop = false;
            grpCommunicationLog.Text = "通信日志";
            // 
            // btnClearCommunicationLog
            // 
            btnClearCommunicationLog.Location = new Point(1250, 11);
            btnClearCommunicationLog.Name = "btnClearCommunicationLog";
            btnClearCommunicationLog.Size = new Size(110, 35);
            btnClearCommunicationLog.TabIndex = 9;
            btnClearCommunicationLog.Text = "清空日志";
            btnClearCommunicationLog.UseVisualStyleBackColor = true;
            // 
            // rtbCommunicationLog
            // 
            rtbCommunicationLog.BackColor = Color.White;
            rtbCommunicationLog.BorderStyle = BorderStyle.FixedSingle;
            rtbCommunicationLog.DetectUrls = false;
            rtbCommunicationLog.Location = new Point(3, 52);
            rtbCommunicationLog.Name = "rtbCommunicationLog";
            rtbCommunicationLog.ReadOnly = true;
            rtbCommunicationLog.Size = new Size(1354, 274);
            rtbCommunicationLog.TabIndex = 0;
            rtbCommunicationLog.Text = "";
            // 
            // grpPlcConnection
            // 
            grpPlcConnection.Controls.Add(lblPlcConnectionStatus);
            grpPlcConnection.Controls.Add(btnPlcDisconnect);
            grpPlcConnection.Controls.Add(btnPlcConnect);
            grpPlcConnection.Controls.Add(txtPlcSlaveId);
            grpPlcConnection.Controls.Add(lblPlcSlaveId);
            grpPlcConnection.Controls.Add(txtPlcPort);
            grpPlcConnection.Controls.Add(lblPlcPort);
            grpPlcConnection.Controls.Add(txtPlcIp);
            grpPlcConnection.Controls.Add(lblPlcIp);
            grpPlcConnection.Location = new Point(6, 6);
            grpPlcConnection.Name = "grpPlcConnection";
            grpPlcConnection.Size = new Size(1360, 184);
            grpPlcConnection.TabIndex = 0;
            grpPlcConnection.TabStop = false;
            grpPlcConnection.Text = "PLC连接配置";
            // 
            // lblPlcConnectionStatus
            // 
            lblPlcConnectionStatus.AutoSize = true;
            lblPlcConnectionStatus.ForeColor = Color.Gray;
            lblPlcConnectionStatus.Location = new Point(1247, 121);
            lblPlcConnectionStatus.Name = "lblPlcConnectionStatus";
            lblPlcConnectionStatus.Size = new Size(72, 27);
            lblPlcConnectionStatus.TabIndex = 8;
            lblPlcConnectionStatus.Text = "未连接";
            // 
            // btnPlcDisconnect
            // 
            btnPlcDisconnect.Enabled = false;
            btnPlcDisconnect.Location = new Point(212, 107);
            btnPlcDisconnect.Name = "btnPlcDisconnect";
            btnPlcDisconnect.Size = new Size(113, 54);
            btnPlcDisconnect.TabIndex = 7;
            btnPlcDisconnect.Text = "断开连接";
            btnPlcDisconnect.UseVisualStyleBackColor = true;
            btnPlcDisconnect.Click += btnPlcDisconnect_Click;
            // 
            // btnPlcConnect
            // 
            btnPlcConnect.Location = new Point(47, 107);
            btnPlcConnect.Name = "btnPlcConnect";
            btnPlcConnect.Size = new Size(113, 54);
            btnPlcConnect.TabIndex = 6;
            btnPlcConnect.Text = "连接PLC";
            btnPlcConnect.UseVisualStyleBackColor = true;
            btnPlcConnect.Click += btnPlcConnect_Click;
            // 
            // txtPlcSlaveId
            // 
            txtPlcSlaveId.Location = new Point(1029, 43);
            txtPlcSlaveId.Name = "txtPlcSlaveId";
            txtPlcSlaveId.Size = new Size(90, 34);
            txtPlcSlaveId.TabIndex = 5;
            txtPlcSlaveId.Text = "1";
            // 
            // lblPlcSlaveId
            // 
            lblPlcSlaveId.AutoSize = true;
            lblPlcSlaveId.Location = new Point(930, 47);
            lblPlcSlaveId.Name = "lblPlcSlaveId";
            lblPlcSlaveId.Size = new Size(93, 27);
            lblPlcSlaveId.TabIndex = 4;
            lblPlcSlaveId.Text = "从站ID：";
            // 
            // txtPlcPort
            // 
            txtPlcPort.Location = new Point(566, 43);
            txtPlcPort.Name = "txtPlcPort";
            txtPlcPort.Size = new Size(90, 34);
            txtPlcPort.TabIndex = 3;
            txtPlcPort.Text = "502";
            // 
            // lblPlcPort
            // 
            lblPlcPort.AutoSize = true;
            lblPlcPort.Location = new Point(461, 47);
            lblPlcPort.Name = "lblPlcPort";
            lblPlcPort.Size = new Size(108, 27);
            lblPlcPort.TabIndex = 2;
            lblPlcPort.Text = "TCP端口：";
            // 
            // txtPlcIp
            // 
            txtPlcIp.Location = new Point(92, 43);
            txtPlcIp.Name = "txtPlcIp";
            txtPlcIp.Size = new Size(90, 34);
            txtPlcIp.TabIndex = 1;
            txtPlcIp.Text = "127.0.0.1";
            // 
            // lblPlcIp
            // 
            lblPlcIp.AutoSize = true;
            lblPlcIp.Location = new Point(6, 47);
            lblPlcIp.Name = "lblPlcIp";
            lblPlcIp.Size = new Size(90, 27);
            lblPlcIp.TabIndex = 0;
            lblPlcIp.Text = "IP地址：";
            // 
            // logs
            // 
            logs.Controls.Add(dgvHistoryRecords);
            logs.Location = new Point(4, 33);
            logs.Name = "logs";
            logs.Padding = new Padding(3);
            logs.Size = new Size(1376, 889);
            logs.TabIndex = 6;
            logs.Text = "系统日志";
            logs.UseVisualStyleBackColor = true;
            // 
            // dgvHistoryRecords
            // 
            dgvHistoryRecords.AllowUserToAddRows = false;
            dgvHistoryRecords.AllowUserToDeleteRows = false;
            dgvHistoryRecords.AllowUserToResizeRows = false;
            dgvHistoryRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistoryRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistoryRecords.Columns.AddRange(new DataGridViewColumn[] { colId, colImageName, colInspectionTime, colDefectType, colAngle, colTotalLength, colHeadWidth, colShaftWidth });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("微软雅黑", 10F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvHistoryRecords.DefaultCellStyle = dataGridViewCellStyle6;
            dgvHistoryRecords.Dock = DockStyle.Bottom;
            dgvHistoryRecords.Location = new Point(3, -2);
            dgvHistoryRecords.MultiSelect = false;
            dgvHistoryRecords.Name = "dgvHistoryRecords";
            dgvHistoryRecords.ReadOnly = true;
            dgvHistoryRecords.RowHeadersVisible = false;
            dgvHistoryRecords.RowHeadersWidth = 62;
            dgvHistoryRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistoryRecords.Size = new Size(1370, 888);
            dgvHistoryRecords.TabIndex = 0;
            dgvHistoryRecords.CellDoubleClick += dgvHistoryRecords_CellDoubleClick;
            dgvHistoryRecords.CellFormatting += dgvHistoryRecords_CellFormatting;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.FillWeight = 45F;
            colId.HeaderText = "记录编号";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colImageName
            // 
            colImageName.DataPropertyName = "ImageName";
            colImageName.FillWeight = 115F;
            colImageName.HeaderText = "图片名称";
            colImageName.MinimumWidth = 8;
            colImageName.Name = "colImageName";
            colImageName.ReadOnly = true;
            // 
            // colInspectionTime
            // 
            colInspectionTime.DataPropertyName = "InspectionTime";
            dataGridViewCellStyle1.Format = "yyyy-MM-dd HH:mm:ss";
            colInspectionTime.DefaultCellStyle = dataGridViewCellStyle1;
            colInspectionTime.FillWeight = 145F;
            colInspectionTime.HeaderText = "检测时间";
            colInspectionTime.MinimumWidth = 8;
            colInspectionTime.Name = "colInspectionTime";
            colInspectionTime.ReadOnly = true;
            // 
            // colDefectType
            // 
            colDefectType.DataPropertyName = "GeometryDefectType";
            colDefectType.FillWeight = 85F;
            colDefectType.HeaderText = "检测分类";
            colDefectType.MinimumWidth = 8;
            colDefectType.Name = "colDefectType";
            colDefectType.ReadOnly = true;
            // 
            // colAngle
            // 
            colAngle.DataPropertyName = "CenterAxisAngle";
            dataGridViewCellStyle2.Format = "F3";
            colAngle.DefaultCellStyle = dataGridViewCellStyle2;
            colAngle.FillWeight = 85F;
            colAngle.HeaderText = "中心轴倾角(°)";
            colAngle.MinimumWidth = 8;
            colAngle.Name = "colAngle";
            colAngle.ReadOnly = true;
            // 
            // colTotalLength
            // 
            colTotalLength.DataPropertyName = "TotalLengthPx";
            dataGridViewCellStyle3.Format = "F1";
            colTotalLength.DefaultCellStyle = dataGridViewCellStyle3;
            colTotalLength.FillWeight = 75F;
            colTotalLength.HeaderText = "总长度(px)";
            colTotalLength.MinimumWidth = 8;
            colTotalLength.Name = "colTotalLength";
            colTotalLength.ReadOnly = true;
            // 
            // colHeadWidth
            // 
            colHeadWidth.DataPropertyName = "HeadWidthPx";
            dataGridViewCellStyle4.Format = "F1";
            colHeadWidth.DefaultCellStyle = dataGridViewCellStyle4;
            colHeadWidth.FillWeight = 75F;
            colHeadWidth.HeaderText = "头部宽度(px)";
            colHeadWidth.MinimumWidth = 8;
            colHeadWidth.Name = "colHeadWidth";
            colHeadWidth.ReadOnly = true;
            // 
            // colShaftWidth
            // 
            colShaftWidth.DataPropertyName = "ShaftWidthPx";
            dataGridViewCellStyle5.Format = "F1";
            colShaftWidth.DefaultCellStyle = dataGridViewCellStyle5;
            colShaftWidth.FillWeight = 85F;
            colShaftWidth.HeaderText = "螺杆直径(px)";
            colShaftWidth.MinimumWidth = 8;
            colShaftWidth.Name = "colShaftWidth";
            colShaftWidth.ReadOnly = true;
            // 
            // infoPanel
            // 
            infoPanel.BackColor = Color.White;
            infoPanel.Controls.Add(panelInspectionResult);
            infoPanel.Dock = DockStyle.Fill;
            infoPanel.Location = new Point(1393, 3);
            infoPanel.Name = "infoPanel";
            infoPanel.Size = new Size(294, 926);
            infoPanel.TabIndex = 1;
            // 
            // panelInspectionResult
            // 
            panelInspectionResult.AutoScroll = true;
            panelInspectionResult.BorderStyle = BorderStyle.FixedSingle;
            panelInspectionResult.Controls.Add(lblHeadContamination);
            panelInspectionResult.Controls.Add(lblShaftContamination);
            panelInspectionResult.Controls.Add(lblDatabaseStatus);
            panelInspectionResult.Controls.Add(lblDatabaseTitle);
            panelInspectionResult.Controls.Add(lblHeadDefect);
            panelInspectionResult.Controls.Add(lblShaftDefect);
            panelInspectionResult.Controls.Add(lblGeometryResult);
            panelInspectionResult.Controls.Add(lblDefectTitle);
            panelInspectionResult.Controls.Add(lblDimensions);
            panelInspectionResult.Controls.Add(lblDimensionsTitle);
            panelInspectionResult.Controls.Add(lblCenterAxis);
            panelInspectionResult.Controls.Add(lblFinalResult);
            panelInspectionResult.Dock = DockStyle.Top;
            panelInspectionResult.Location = new Point(0, 0);
            panelInspectionResult.Name = "panelInspectionResult";
            panelInspectionResult.Size = new Size(294, 934);
            panelInspectionResult.TabIndex = 3;
            // 
            // lblHeadContamination
            // 
            lblHeadContamination.BorderStyle = BorderStyle.FixedSingle;
            lblHeadContamination.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblHeadContamination.Location = new Point(18, 481);
            lblHeadContamination.Name = "lblHeadContamination";
            lblHeadContamination.Size = new Size(260, 35);
            lblHeadContamination.TabIndex = 11;
            lblHeadContamination.Text = "头部脏污：等待检测";
            lblHeadContamination.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblShaftContamination
            // 
            lblShaftContamination.BorderStyle = BorderStyle.FixedSingle;
            lblShaftContamination.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblShaftContamination.Location = new Point(18, 441);
            lblShaftContamination.Name = "lblShaftContamination";
            lblShaftContamination.Size = new Size(260, 35);
            lblShaftContamination.TabIndex = 10;
            lblShaftContamination.Text = "螺杆脏污：等待检测";
            lblShaftContamination.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDatabaseStatus
            // 
            lblDatabaseStatus.BackColor = Color.White;
            lblDatabaseStatus.BorderStyle = BorderStyle.FixedSingle;
            lblDatabaseStatus.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblDatabaseStatus.ForeColor = Color.Gray;
            lblDatabaseStatus.Location = new Point(19, 564);
            lblDatabaseStatus.Name = "lblDatabaseStatus";
            lblDatabaseStatus.Size = new Size(260, 35);
            lblDatabaseStatus.TabIndex = 9;
            lblDatabaseStatus.Text = "等待保存";
            lblDatabaseStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDatabaseTitle
            // 
            lblDatabaseTitle.BackColor = Color.Gainsboro;
            lblDatabaseTitle.Font = new Font("微软雅黑", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblDatabaseTitle.ForeColor = Color.FromArgb(30, 45, 65);
            lblDatabaseTitle.Location = new Point(18, 531);
            lblDatabaseTitle.Name = "lblDatabaseTitle";
            lblDatabaseTitle.Size = new Size(260, 28);
            lblDatabaseTitle.TabIndex = 8;
            lblDatabaseTitle.Text = "数据库状态";
            lblDatabaseTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHeadDefect
            // 
            lblHeadDefect.BorderStyle = BorderStyle.FixedSingle;
            lblHeadDefect.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblHeadDefect.Location = new Point(18, 401);
            lblHeadDefect.Name = "lblHeadDefect";
            lblHeadDefect.Size = new Size(260, 35);
            lblHeadDefect.TabIndex = 7;
            lblHeadDefect.Text = "头部划痕：等待检测";
            lblHeadDefect.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblShaftDefect
            // 
            lblShaftDefect.BorderStyle = BorderStyle.FixedSingle;
            lblShaftDefect.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblShaftDefect.Location = new Point(18, 361);
            lblShaftDefect.Name = "lblShaftDefect";
            lblShaftDefect.Size = new Size(260, 35);
            lblShaftDefect.TabIndex = 6;
            lblShaftDefect.Text = "螺杆划痕：等待检测";
            lblShaftDefect.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGeometryResult
            // 
            lblGeometryResult.BorderStyle = BorderStyle.FixedSingle;
            lblGeometryResult.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblGeometryResult.Location = new Point(18, 321);
            lblGeometryResult.Name = "lblGeometryResult";
            lblGeometryResult.Size = new Size(260, 35);
            lblGeometryResult.TabIndex = 5;
            lblGeometryResult.Text = "几何缺陷：等待检测";
            lblGeometryResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDefectTitle
            // 
            lblDefectTitle.BackColor = Color.Gainsboro;
            lblDefectTitle.Font = new Font("微软雅黑", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblDefectTitle.ForeColor = Color.FromArgb(30, 45, 65);
            lblDefectTitle.Location = new Point(18, 288);
            lblDefectTitle.Name = "lblDefectTitle";
            lblDefectTitle.Size = new Size(260, 28);
            lblDefectTitle.TabIndex = 4;
            lblDefectTitle.Text = "缺陷检测结果";
            lblDefectTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDimensions
            // 
            lblDimensions.BorderStyle = BorderStyle.FixedSingle;
            lblDimensions.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblDimensions.ForeColor = SystemColors.ControlText;
            lblDimensions.Location = new Point(18, 163);
            lblDimensions.Name = "lblDimensions";
            lblDimensions.Size = new Size(260, 110);
            lblDimensions.TabIndex = 3;
            lblDimensions.Text = "等待检测...";
            lblDimensions.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDimensionsTitle
            // 
            lblDimensionsTitle.BackColor = Color.Gainsboro;
            lblDimensionsTitle.Font = new Font("微软雅黑", 9F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblDimensionsTitle.ForeColor = Color.FromArgb(30, 45, 65);
            lblDimensionsTitle.Location = new Point(18, 130);
            lblDimensionsTitle.Name = "lblDimensionsTitle";
            lblDimensionsTitle.Size = new Size(260, 28);
            lblDimensionsTitle.TabIndex = 2;
            lblDimensionsTitle.Text = "几何测量结果";
            lblDimensionsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCenterAxis
            // 
            lblCenterAxis.BackColor = Color.White;
            lblCenterAxis.Font = new Font("微软雅黑", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblCenterAxis.ForeColor = Color.Black;
            lblCenterAxis.Location = new Point(18, 85);
            lblCenterAxis.Name = "lblCenterAxis";
            lblCenterAxis.Size = new Size(260, 30);
            lblCenterAxis.TabIndex = 1;
            lblCenterAxis.Text = "中心轴角度：--";
            lblCenterAxis.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFinalResult
            // 
            lblFinalResult.BackColor = Color.WhiteSmoke;
            lblFinalResult.BorderStyle = BorderStyle.FixedSingle;
            lblFinalResult.Font = new Font("微软雅黑", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblFinalResult.ForeColor = Color.Gray;
            lblFinalResult.Location = new Point(18, 13);
            lblFinalResult.Name = "lblFinalResult";
            lblFinalResult.Size = new Size(260, 55);
            lblFinalResult.TabIndex = 0;
            lblFinalResult.Text = "等待检测";
            lblFinalResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // statusStripMain
            // 
            statusStripMain.ImageScalingSize = new Size(24, 24);
            statusStripMain.Items.AddRange(new ToolStripItem[] { lblSystemStatusBar, lblPlcStatusBar, lblInspectionStatusBar, lblDateTimeBar });
            statusStripMain.Location = new Point(11, 1034);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Size = new Size(1696, 31);
            statusStripMain.SizingGrip = false;
            statusStripMain.TabIndex = 2;
            statusStripMain.Text = "statusStrip1";
            // 
            // lblSystemStatusBar
            // 
            lblSystemStatusBar.Name = "lblSystemStatusBar";
            lblSystemStatusBar.Size = new Size(82, 24);
            lblSystemStatusBar.Text = "系统就绪";
            lblSystemStatusBar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPlcStatusBar
            // 
            lblPlcStatusBar.Name = "lblPlcStatusBar";
            lblPlcStatusBar.Size = new Size(1437, 24);
            lblPlcStatusBar.Spring = true;
            lblPlcStatusBar.Text = "PLC：未连接";
            // 
            // lblInspectionStatusBar
            // 
            lblInspectionStatusBar.Name = "lblInspectionStatusBar";
            lblInspectionStatusBar.Size = new Size(136, 24);
            lblInspectionStatusBar.Text = "最近检测：暂无";
            // 
            // lblDateTimeBar
            // 
            lblDateTimeBar.Name = "lblDateTimeBar";
            lblDateTimeBar.Size = new Size(26, 24);
            lblDateTimeBar.Text = "--";
            // 
            // timerPlcMonitor
            // 
            timerPlcMonitor.Interval = 500;
            timerPlcMonitor.Tick += timerPlcMonitor_Tick;
            // 
            // timerStatusClock
            // 
            timerStatusClock.Enabled = true;
            timerStatusClock.Interval = 1000;
            timerStatusClock.Tick += timerStatusClock_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1718, 1076);
            Controls.Add(mainLayout);
            Font = new Font("微软雅黑", 10F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "工业紧固件视觉检测系统v1.0";
            Load += Form1_Load;
            mainLayout.ResumeLayout(false);
            mainLayout.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            actionPanel.ResumeLayout(false);
            mainContentLayout.ResumeLayout(false);
            imageTabs.ResumeLayout(false);
            result.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxRotated).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProfile).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxWidthProfile).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxContour).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBinary).EndInit();
            connection.ResumeLayout(false);
            grpPlcRegisters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlcRegisters).EndInit();
            grpCommunicationLog.ResumeLayout(false);
            grpPlcConnection.ResumeLayout(false);
            grpPlcConnection.PerformLayout();
            logs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistoryRecords).EndInit();
            infoPanel.ResumeLayout(false);
            panelInspectionResult.ResumeLayout(false);
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnLoadImage;
        private Button btnAutoRotate;
        private TableLayoutPanel mainLayout;
        private TableLayoutPanel headerPanel;
        private Label titleLable;
        private FlowLayoutPanel actionPanel;
        private TableLayoutPanel mainContentLayout;
        private TabControl imageTabs;
        private TabPage result;
        private TabPage tabPage5;
        private TabPage connection;
        private TabPage logs;
        private PictureBox pictureBox1;
        private Panel infoPanel;
        private PictureBox pictureBoxRotated;
        private Button btnPreprocess;
        private Button btnDetectContour;
        private Button btnRotate;
        private Button btnDetectCenterAxis;
        private Button btnRefineRotation;
        private DataGridView dgvHistoryRecords;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colImageName;
        private DataGridViewTextBoxColumn colInspectionTime;
        private DataGridViewTextBoxColumn colDefectType;
        private DataGridViewTextBoxColumn colAngle;
        private DataGridViewTextBoxColumn colTotalLength;
        private DataGridViewTextBoxColumn colHeadWidth;
        private DataGridViewTextBoxColumn colShaftWidth;
        private Panel panelInspectionResult;
        private Label lblFinalResult;
        private Label lblCenterAxis;
        private Label lblDimensions;
        private Label lblDimensionsTitle;
        private Label lblHeadDefect;
        private Label lblShaftDefect;
        private Label lblGeometryResult;
        private Label lblDefectTitle;
        private Label lblDatabaseStatus;
        private Label lblDatabaseTitle;
        private Label lblShaftContamination;
        private Label lblHeadContamination;
        private GroupBox grpPlcRegisters;
        private GroupBox grpCommunicationLog;
        private GroupBox grpPlcConnection;
        private Label lblPlcPort;
        private TextBox txtPlcIp;
        private Label lblPlcIp;
        private TextBox txtPlcSlaveId;
        private Label lblPlcSlaveId;
        private TextBox txtPlcPort;
        private Label lblPlcConnectionStatus;
        private Button btnPlcDisconnect;
        private Button btnPlcConnect;
        private DataGridView dgvPlcRegisters;
        private DataGridViewTextBoxColumn colAddress;
        private DataGridViewTextBoxColumn colFunction;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colDescription;
        private DataGridViewTextBoxColumn colUpdateTime;
        private RichTextBox rtbCommunicationLog;
        private Button btnClearCommunicationLog;
        private Button btnReadPlcRegisters;
        private System.Windows.Forms.Timer timerPlcMonitor;
        private StatusStrip statusStripMain;
        private ToolStripStatusLabel lblSystemStatusBar;
        private ToolStripStatusLabel lblPlcStatusBar;
        private ToolStripStatusLabel lblInspectionStatusBar;
        private ToolStripStatusLabel lblDateTimeBar;
        private System.Windows.Forms.Timer timerStatusClock;
        private PictureBox pictureBoxWidthProfile;
        private PictureBox pictureBoxContour;
        private PictureBox pictureBoxBinary;
        private PictureBox pictureBoxProfile;
        private Label lblShaftProfileTitle;
        private Label lblWidthProfileTitle;
        private Label lblContourTitle;
        private Label lblBinaryTitle;
    }
}
