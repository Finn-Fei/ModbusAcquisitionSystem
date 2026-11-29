using ModbusAcquisitionSystem.UI;

namespace ModbusAcquisitionSystem
{
    partial class MainForm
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
            panelTop = new Panel();
            panelTopDivider = new Panel();
            logoMark1 = new LogoMark();
            lblBrand = new Label();
            lblBrandSub = new Label();
            lblStatus = new PillLabel();
            btnStop = new RoundedButton();
            btnStart = new RoundedButton();
            panelLeft = new Panel();
            lblMenu = new Label();
            btnNavReport = new NavButton();
            btnNavMonitor = new NavButton();
            btnNavRegister = new NavButton();
            btnNavDevice = new NavButton();
            panelNavFooter = new Panel();
            skinSwitcher1 = new SkinSwitcher();
            lblSkin = new Label();
            lblVersion = new Label();
            panelMain = new Panel();
            panelReport = new Panel();
            tlpReport = new TableLayoutPanel();
            cardReport = new PanelCard();
            dgvReport = new DataGridView();
            lblReportTitle = new Label();
            cardStats = new PanelCard();
            dgvStatistics = new DataGridView();
            lblStatsTitle = new Label();
            panel3 = new PanelCard();
            chkAutoExport = new ThemedCheckBox();
            btnBrowsePath = new RoundedButton();
            inputHostPath = new InputHost();
            txtExportPath = new TextBox();
            btndaochu = new RoundedButton();
            btnrefresh = new RoundedButton();
            panelMonitor = new Panel();
            splitContainer1 = new SplitContainer();
            splitContainerChart = new SplitContainer();
            cardChart = new PanelCard();
            formsPlot = new ScottPlot.WinForms.FormsPlot();
            cardCurves = new PanelCard();
            flowLayoutCurves = new FlowLayoutPanel();
            lblCurves = new Label();
            cardRealtime = new PanelCard();
            dgvRealtime = new DataGridView();
            colRtTag = new DataGridViewTextBoxColumn();
            colRtValue = new DataGridViewTextBoxColumn();
            colRtUnit = new DataGridViewTextBoxColumn();
            colRtTime = new DataGridViewTextBoxColumn();
            colRtStatus = new DataGridViewTextBoxColumn();
            lblRealtimeTitle = new Label();
            panelRegister = new Panel();
            cardRegister = new PanelCard();
            dgvTags = new DataGridView();
            colTagName = new DataGridViewTextBoxColumn();
            colTagDevice = new DataGridViewComboBoxColumn();
            colTagAddr = new DataGridViewTextBoxColumn();
            colTagFunc = new DataGridViewComboBoxColumn();
            colTagType = new DataGridViewComboBoxColumn();
            colTagOrder = new DataGridViewComboBoxColumn();
            colTagScale = new DataGridViewTextBoxColumn();
            colTagOffset = new DataGridViewTextBoxColumn();
            colTagUnit = new DataGridViewTextBoxColumn();
            colTagDec = new DataGridViewTextBoxColumn();
            colTagEnable = new DataGridViewCheckBoxColumn();
            panelRegistertoolbar = new Panel();
            lblRegisterTitle = new Label();
            btnsavetag = new RoundedButton();
            btndeletetag = new RoundedButton();
            btnnewaddtag = new RoundedButton();
            panelDevice = new Panel();
            cardDevice = new PanelCard();
            dgvDevices = new DataGridView();
            colDeviceName = new DataGridViewTextBoxColumn();
            colConnType = new DataGridViewComboBoxColumn();
            colPortName = new DataGridViewComboBoxColumn();
            colBaudRate = new DataGridViewTextBoxColumn();
            colIpAddress = new DataGridViewTextBoxColumn();
            colTcpPort = new DataGridViewTextBoxColumn();
            colSlaveId = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            panelDeviceToolbar = new Panel();
            lblDeviceTitle = new Label();
            btnsave = new RoundedButton();
            btndelete = new RoundedButton();
            btnnewadd = new RoundedButton();
            panelTop.SuspendLayout();
            panelLeft.SuspendLayout();
            panelNavFooter.SuspendLayout();
            panelMain.SuspendLayout();
            panelReport.SuspendLayout();
            tlpReport.SuspendLayout();
            cardReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            cardStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).BeginInit();
            panel3.SuspendLayout();
            inputHostPath.SuspendLayout();
            panelMonitor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerChart).BeginInit();
            splitContainerChart.Panel1.SuspendLayout();
            splitContainerChart.Panel2.SuspendLayout();
            splitContainerChart.SuspendLayout();
            cardChart.SuspendLayout();
            cardCurves.SuspendLayout();
            cardRealtime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRealtime).BeginInit();
            panelRegister.SuspendLayout();
            cardRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTags).BeginInit();
            panelRegistertoolbar.SuspendLayout();
            panelDevice.SuspendLayout();
            cardDevice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
            panelDeviceToolbar.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(panelTopDivider);
            panelTop.Controls.Add(logoMark1);
            panelTop.Controls.Add(lblBrand);
            panelTop.Controls.Add(lblBrandSub);
            panelTop.Controls.Add(lblStatus);
            panelTop.Controls.Add(btnStop);
            panelTop.Controls.Add(btnStart);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1280, 72);
            panelTop.TabIndex = 0;
            // 
            // panelTopDivider
            // 
            panelTopDivider.BackColor = Color.FromArgb(231, 235, 242);
            panelTopDivider.Dock = DockStyle.Bottom;
            panelTopDivider.Location = new Point(0, 71);
            panelTopDivider.Name = "panelTopDivider";
            panelTopDivider.Size = new Size(1280, 1);
            panelTopDivider.TabIndex = 7;
            // 
            // logoMark1
            // 
            logoMark1.BackColor = Color.White;
            logoMark1.Location = new Point(24, 17);
            logoMark1.Name = "logoMark1";
            logoMark1.Size = new Size(38, 38);
            logoMark1.TabIndex = 4;
            logoMark1.Text = "logoMark1";
            // 
            // lblBrand
            // 
            lblBrand.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblBrand.ForeColor = Color.FromArgb(31, 41, 55);
            lblBrand.Location = new Point(74, 14);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(300, 26);
            lblBrand.TabIndex = 5;
            lblBrand.Text = "Modbus 数据采集系统";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBrandSub
            // 
            lblBrandSub.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblBrandSub.ForeColor = Color.FromArgb(152, 162, 178);
            lblBrandSub.Location = new Point(76, 40);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(300, 18);
            lblBrandSub.TabIndex = 6;
            lblBrandSub.Text = "RTU / TCP 实时采集与监控";
            lblBrandSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Location = new Point(718, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(300, 36);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "待机";
            // 
            // btnStop
            // 
            btnStop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStop.Location = new Point(1034, 17);
            btnStop.Name = "btnStop";
            btnStop.Radius = 9;
            btnStop.Size = new Size(100, 38);
            btnStop.TabIndex = 1;
            btnStop.Text = "停止采集";
            btnStop.Variant = ButtonVariant.Danger;
            btnStop.Click += btnStop_Click;
            // 
            // btnStart
            // 
            btnStart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStart.Location = new Point(1144, 17);
            btnStart.Name = "btnStart";
            btnStart.Radius = 9;
            btnStart.Size = new Size(112, 38);
            btnStart.TabIndex = 0;
            btnStart.Text = "开始采集";
            btnStart.Variant = ButtonVariant.Success;
            btnStart.Click += btnStart_Click;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.White;
            panelLeft.Controls.Add(panelNavFooter);
            panelLeft.Controls.Add(btnNavReport);
            panelLeft.Controls.Add(btnNavMonitor);
            panelLeft.Controls.Add(btnNavRegister);
            panelLeft.Controls.Add(btnNavDevice);
            panelLeft.Controls.Add(lblMenu);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 72);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(200, 748);
            panelLeft.TabIndex = 1;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = false;
            lblMenu.Dock = DockStyle.Top;
            lblMenu.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblMenu.ForeColor = Color.FromArgb(152, 162, 178);
            lblMenu.Location = new Point(0, 0);
            lblMenu.Name = "lblMenu";
            lblMenu.Padding = new Padding(26, 0, 0, 0);
            lblMenu.Size = new Size(200, 40);
            lblMenu.TabIndex = 6;
            lblMenu.Text = "功能菜单";
            lblMenu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnNavReport
            // 
            btnNavReport.Dock = DockStyle.Top;
            btnNavReport.Glyph = NavGlyph.Report;
            btnNavReport.Location = new Point(0, 180);
            btnNavReport.Name = "btnNavReport";
            btnNavReport.Size = new Size(200, 48);
            btnNavReport.TabIndex = 5;
            btnNavReport.Text = "数据报表";
            btnNavReport.Click += btnNavReport_Click;
            // 
            // btnNavMonitor
            // 
            btnNavMonitor.Dock = DockStyle.Top;
            btnNavMonitor.Glyph = NavGlyph.Monitor;
            btnNavMonitor.Location = new Point(0, 132);
            btnNavMonitor.Name = "btnNavMonitor";
            btnNavMonitor.Size = new Size(200, 48);
            btnNavMonitor.TabIndex = 4;
            btnNavMonitor.Text = "实时监控";
            btnNavMonitor.Click += btnNavMonitor_Click;
            // 
            // btnNavRegister
            // 
            btnNavRegister.Dock = DockStyle.Top;
            btnNavRegister.Glyph = NavGlyph.Register;
            btnNavRegister.Location = new Point(0, 84);
            btnNavRegister.Name = "btnNavRegister";
            btnNavRegister.Size = new Size(200, 48);
            btnNavRegister.TabIndex = 3;
            btnNavRegister.Text = "寄存器配置";
            btnNavRegister.Click += btnNavRegister_Click;
            // 
            // btnNavDevice
            // 
            btnNavDevice.Dock = DockStyle.Top;
            btnNavDevice.Glyph = NavGlyph.Device;
            btnNavDevice.Location = new Point(0, 36);
            btnNavDevice.Name = "btnNavDevice";
            btnNavDevice.Size = new Size(200, 48);
            btnNavDevice.TabIndex = 2;
            btnNavDevice.Text = "设备配置";
            btnNavDevice.Click += btnNavDevice_Click;
            // 
            // panelNavFooter
            // 
            panelNavFooter.Controls.Add(skinSwitcher1);
            panelNavFooter.Controls.Add(lblSkin);
            panelNavFooter.Controls.Add(lblVersion);
            panelNavFooter.Dock = DockStyle.Bottom;
            panelNavFooter.Location = new Point(0, 648);
            panelNavFooter.Name = "panelNavFooter";
            panelNavFooter.Size = new Size(200, 100);
            panelNavFooter.TabIndex = 7;
            // 
            // skinSwitcher1
            // 
            skinSwitcher1.BackColor = Color.Transparent;
            skinSwitcher1.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 134);
            skinSwitcher1.Location = new Point(22, 36);
            skinSwitcher1.Name = "skinSwitcher1";
            skinSwitcher1.Size = new Size(160, 30);
            skinSwitcher1.TabIndex = 2;
            // 
            // lblSkin
            // 
            lblSkin.Font = new Font("Microsoft YaHei UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblSkin.ForeColor = Color.FromArgb(152, 162, 178);
            lblSkin.Location = new Point(24, 14);
            lblSkin.Name = "lblSkin";
            lblSkin.Size = new Size(140, 18);
            lblSkin.TabIndex = 1;
            lblSkin.Text = "外观主题";
            lblSkin.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVersion
            // 
            lblVersion.Font = new Font("Microsoft YaHei UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 134);
            lblVersion.ForeColor = Color.FromArgb(173, 182, 195);
            lblVersion.Location = new Point(24, 72);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(160, 18);
            lblVersion.TabIndex = 0;
            lblVersion.Text = "Modbus 采集 · v1.0";
            lblVersion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(242, 245, 250);
            panelMain.Controls.Add(panelReport);
            panelMain.Controls.Add(panelMonitor);
            panelMain.Controls.Add(panelRegister);
            panelMain.Controls.Add(panelDevice);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(200, 72);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(18, 16, 18, 16);
            panelMain.Size = new Size(1080, 748);
            panelMain.TabIndex = 2;
            // 
            // panelReport
            // 
            panelReport.BackColor = Color.FromArgb(242, 245, 250);
            panelReport.Controls.Add(tlpReport);
            panelReport.Controls.Add(panel3);
            panelReport.Dock = DockStyle.Fill;
            panelReport.Location = new Point(18, 16);
            panelReport.Name = "panelReport";
            panelReport.Size = new Size(1044, 716);
            panelReport.TabIndex = 0;
            panelReport.Visible = false;
            // 
            // tlpReport
            // 
            tlpReport.BackColor = Color.FromArgb(242, 245, 250);
            tlpReport.ColumnCount = 1;
            tlpReport.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpReport.Controls.Add(cardReport, 0, 0);
            tlpReport.Controls.Add(cardStats, 0, 1);
            tlpReport.Dock = DockStyle.Fill;
            tlpReport.Location = new Point(0, 80);
            tlpReport.Name = "tlpReport";
            tlpReport.RowCount = 2;
            tlpReport.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
            tlpReport.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            tlpReport.Size = new Size(1044, 636);
            tlpReport.TabIndex = 1;
            // 
            // cardReport
            // 
            cardReport.Controls.Add(dgvReport);
            cardReport.Controls.Add(lblReportTitle);
            cardReport.Dock = DockStyle.Fill;
            cardReport.Location = new Point(0, 10);
            cardReport.Margin = new Padding(0, 10, 0, 10);
            cardReport.Name = "cardReport";
            cardReport.Padding = new Padding(16, 12, 16, 16);
            cardReport.Size = new Size(1044, 374);
            cardReport.TabIndex = 0;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(16, 40);
            dgvReport.Name = "dgvReport";
            dgvReport.Size = new Size(1012, 318);
            dgvReport.TabIndex = 1;
            // 
            // lblReportTitle
            // 
            lblReportTitle.Dock = DockStyle.Top;
            lblReportTitle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblReportTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblReportTitle.Location = new Point(16, 12);
            lblReportTitle.Name = "lblReportTitle";
            lblReportTitle.Size = new Size(1012, 28);
            lblReportTitle.TabIndex = 0;
            lblReportTitle.Text = "采集数据";
            lblReportTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardStats
            // 
            cardStats.Controls.Add(dgvStatistics);
            cardStats.Controls.Add(lblStatsTitle);
            cardStats.Dock = DockStyle.Fill;
            cardStats.Location = new Point(0, 394);
            cardStats.Margin = new Padding(0, 0, 0, 0);
            cardStats.Name = "cardStats";
            cardStats.Padding = new Padding(16, 12, 16, 16);
            cardStats.Size = new Size(1044, 242);
            cardStats.TabIndex = 1;
            // 
            // dgvStatistics
            // 
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.AllowUserToDeleteRows = false;
            dgvStatistics.BackgroundColor = Color.White;
            dgvStatistics.BorderStyle = BorderStyle.None;
            dgvStatistics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStatistics.Dock = DockStyle.Fill;
            dgvStatistics.Location = new Point(16, 40);
            dgvStatistics.Name = "dgvStatistics";
            dgvStatistics.Size = new Size(1012, 186);
            dgvStatistics.TabIndex = 1;
            // 
            // lblStatsTitle
            // 
            lblStatsTitle.Dock = DockStyle.Top;
            lblStatsTitle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblStatsTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblStatsTitle.Location = new Point(16, 12);
            lblStatsTitle.Name = "lblStatsTitle";
            lblStatsTitle.Size = new Size(1012, 28);
            lblStatsTitle.TabIndex = 0;
            lblStatsTitle.Text = "点位统计";
            lblStatsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.Controls.Add(chkAutoExport);
            panel3.Controls.Add(btnBrowsePath);
            panel3.Controls.Add(inputHostPath);
            panel3.Controls.Add(btndaochu);
            panel3.Controls.Add(btnrefresh);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(16, 12, 16, 12);
            panel3.Size = new Size(1044, 80);
            panel3.TabIndex = 0;
            // 
            // chkAutoExport
            // 
            chkAutoExport.AutoSize = false;
            chkAutoExport.Font = new Font("Microsoft YaHei UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 134);
            chkAutoExport.ForeColor = Color.FromArgb(107, 118, 136);
            chkAutoExport.Location = new Point(696, 18);
            chkAutoExport.Name = "chkAutoExport";
            chkAutoExport.Size = new Size(236, 22);
            chkAutoExport.TabIndex = 4;
            chkAutoExport.Text = "停止采集时自动生成 Excel 表";
            // 
            // btnBrowsePath
            // 
            btnBrowsePath.Location = new Point(596, 10);
            btnBrowsePath.Name = "btnBrowsePath";
            btnBrowsePath.Radius = 8;
            btnBrowsePath.Size = new Size(84, 36);
            btnBrowsePath.TabIndex = 3;
            btnBrowsePath.Text = "浏览";
            btnBrowsePath.Variant = ButtonVariant.Secondary;
            btnBrowsePath.Click += btnBrowsePath_Click;
            // 
            // inputHostPath
            // 
            inputHostPath.Controls.Add(txtExportPath);
            inputHostPath.Location = new Point(208, 10);
            inputHostPath.Name = "inputHostPath";
            inputHostPath.Radius = 8;
            inputHostPath.Size = new Size(380, 36);
            inputHostPath.TabIndex = 2;
            // 
            // txtExportPath
            // 
            txtExportPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtExportPath.BackColor = Color.FromArgb(248, 250, 253);
            txtExportPath.BorderStyle = BorderStyle.None;
            txtExportPath.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            txtExportPath.ForeColor = Color.FromArgb(31, 41, 55);
            txtExportPath.Location = new Point(12, 8);
            txtExportPath.Name = "txtExportPath";
            txtExportPath.Size = new Size(356, 20);
            txtExportPath.TabIndex = 0;
            // 
            // btndaochu
            // 
            btndaochu.Location = new Point(108, 10);
            btndaochu.Name = "btndaochu";
            btndaochu.Radius = 8;
            btndaochu.Size = new Size(88, 36);
            btndaochu.TabIndex = 1;
            btndaochu.Text = "导出";
            btndaochu.Variant = ButtonVariant.Primary;
            btndaochu.Click += btndaochu_Click;
            // 
            // btnrefresh
            // 
            btnrefresh.Location = new Point(16, 10);
            btnrefresh.Name = "btnrefresh";
            btnrefresh.Radius = 8;
            btnrefresh.Size = new Size(84, 36);
            btnrefresh.TabIndex = 0;
            btnrefresh.Text = "刷新";
            btnrefresh.Variant = ButtonVariant.Secondary;
            btnrefresh.Click += btnrefresh_Click;
            // 
            // panelMonitor
            // 
            panelMonitor.BackColor = Color.FromArgb(242, 245, 250);
            panelMonitor.Controls.Add(splitContainer1);
            panelMonitor.Dock = DockStyle.Fill;
            panelMonitor.Location = new Point(18, 16);
            panelMonitor.Name = "panelMonitor";
            panelMonitor.Size = new Size(1044, 716);
            panelMonitor.TabIndex = 0;
            // 
            // splitContainer1
            // 
            splitContainer1.BackColor = Color.FromArgb(242, 245, 250);
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(242, 245, 250);
            splitContainer1.Panel1.Controls.Add(splitContainerChart);
            splitContainer1.Panel1MinSize = 180;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.FromArgb(242, 245, 250);
            splitContainer1.Panel2.Controls.Add(cardRealtime);
            splitContainer1.Panel2.Padding = new Padding(0, 10, 0, 0);
            splitContainer1.Panel2MinSize = 160;
            splitContainer1.Size = new Size(1044, 716);
            splitContainer1.SplitterDistance = 420;
            splitContainer1.SplitterWidth = 2;
            splitContainer1.TabIndex = 0;
            // 
            // splitContainerChart
            // 
            splitContainerChart.BackColor = Color.FromArgb(242, 245, 250);
            splitContainerChart.Dock = DockStyle.Fill;
            splitContainerChart.FixedPanel = FixedPanel.Panel2;
            splitContainerChart.Location = new Point(0, 0);
            splitContainerChart.Name = "splitContainerChart";
            // 
            // splitContainerChart.Panel1
            // 
            splitContainerChart.Panel1.BackColor = Color.FromArgb(242, 245, 250);
            splitContainerChart.Panel1.Controls.Add(cardChart);
            // 
            // splitContainerChart.Panel2
            // 
            splitContainerChart.Panel2.BackColor = Color.FromArgb(242, 245, 250);
            splitContainerChart.Panel2.Controls.Add(cardCurves);
            splitContainerChart.Panel2.Padding = new Padding(10, 0, 0, 0);
            splitContainerChart.Panel2MinSize = 210;
            splitContainerChart.Size = new Size(1044, 420);
            splitContainerChart.SplitterDistance = 815;
            splitContainerChart.SplitterWidth = 2;
            splitContainerChart.TabIndex = 0;
            // 
            // cardChart
            // 
            cardChart.Controls.Add(formsPlot);
            cardChart.Dock = DockStyle.Fill;
            cardChart.Location = new Point(0, 0);
            cardChart.Name = "cardChart";
            cardChart.Padding = new Padding(8);
            cardChart.Size = new Size(864, 420);
            cardChart.TabIndex = 0;
            // 
            // formsPlot
            // 
            formsPlot.BackColor = Color.White;
            formsPlot.Dock = DockStyle.Fill;
            formsPlot.Location = new Point(8, 8);
            formsPlot.Name = "formsPlot";
            formsPlot.Size = new Size(848, 404);
            formsPlot.TabIndex = 1;
            formsPlot.MouseLeave += formsPlot_MouseLeave;
            // 
            // cardCurves
            // 
            cardCurves.Controls.Add(flowLayoutCurves);
            cardCurves.Controls.Add(lblCurves);
            cardCurves.Dock = DockStyle.Fill;
            cardCurves.Location = new Point(10, 0);
            cardCurves.Name = "cardCurves";
            cardCurves.Padding = new Padding(12, 12, 8, 12);
            cardCurves.Size = new Size(170, 420);
            cardCurves.TabIndex = 0;
            // 
            // flowLayoutCurves
            // 
            flowLayoutCurves.AutoScroll = true;
            flowLayoutCurves.BackColor = Color.White;
            flowLayoutCurves.Dock = DockStyle.Fill;
            flowLayoutCurves.FlowDirection = FlowDirection.TopDown;
            flowLayoutCurves.Location = new Point(12, 40);
            flowLayoutCurves.Name = "flowLayoutCurves";
            flowLayoutCurves.Size = new Size(150, 368);
            flowLayoutCurves.TabIndex = 0;
            flowLayoutCurves.WrapContents = false;
            // 
            // lblCurves
            // 
            lblCurves.Dock = DockStyle.Top;
            lblCurves.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblCurves.ForeColor = Color.FromArgb(31, 41, 55);
            lblCurves.Location = new Point(12, 12);
            lblCurves.Name = "lblCurves";
            lblCurves.Size = new Size(150, 28);
            lblCurves.TabIndex = 1;
            lblCurves.Text = "显示曲线";
            lblCurves.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardRealtime
            // 
            cardRealtime.Controls.Add(dgvRealtime);
            cardRealtime.Controls.Add(lblRealtimeTitle);
            cardRealtime.Dock = DockStyle.Fill;
            cardRealtime.Location = new Point(0, 10);
            cardRealtime.Name = "cardRealtime";
            cardRealtime.Padding = new Padding(16, 12, 16, 16);
            cardRealtime.Size = new Size(1044, 284);
            cardRealtime.TabIndex = 0;
            // 
            // dgvRealtime
            // 
            dgvRealtime.AllowUserToAddRows = false;
            dgvRealtime.AllowUserToDeleteRows = false;
            dgvRealtime.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRealtime.BackgroundColor = Color.White;
            dgvRealtime.BorderStyle = BorderStyle.None;
            dgvRealtime.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRealtime.Columns.AddRange(new DataGridViewColumn[] { colRtTag, colRtValue, colRtUnit, colRtTime, colRtStatus });
            dgvRealtime.Dock = DockStyle.Fill;
            dgvRealtime.Location = new Point(16, 40);
            dgvRealtime.Name = "dgvRealtime";
            dgvRealtime.ReadOnly = true;
            dgvRealtime.Size = new Size(1012, 228);
            dgvRealtime.TabIndex = 0;
            dgvRealtime.CellFormatting += dgvRealtime_CellFormatting;
            // 
            // colRtTag
            // 
            colRtTag.DataPropertyName = "TagFullName";
            colRtTag.HeaderText = "点位名";
            colRtTag.MinimumWidth = 6;
            colRtTag.Name = "colRtTag";
            colRtTag.ReadOnly = true;
            // 
            // colRtValue
            // 
            colRtValue.DataPropertyName = "Value";
            colRtValue.DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" };
            colRtValue.HeaderText = "数值";
            colRtValue.MinimumWidth = 6;
            colRtValue.Name = "colRtValue";
            colRtValue.ReadOnly = true;
            // 
            // colRtUnit
            // 
            colRtUnit.DataPropertyName = "Unit";
            colRtUnit.HeaderText = "单位";
            colRtUnit.MinimumWidth = 6;
            colRtUnit.Name = "colRtUnit";
            colRtUnit.ReadOnly = true;
            // 
            // colRtTime
            // 
            colRtTime.DataPropertyName = "UpdateTime";
            colRtTime.HeaderText = "更新时间";
            colRtTime.MinimumWidth = 6;
            colRtTime.Name = "colRtTime";
            colRtTime.ReadOnly = true;
            // 
            // colRtStatus
            // 
            colRtStatus.DataPropertyName = "Status";
            colRtStatus.HeaderText = "状态";
            colRtStatus.MinimumWidth = 6;
            colRtStatus.Name = "colRtStatus";
            colRtStatus.ReadOnly = true;
            // 
            // lblRealtimeTitle
            // 
            lblRealtimeTitle.Dock = DockStyle.Top;
            lblRealtimeTitle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblRealtimeTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblRealtimeTitle.Location = new Point(16, 12);
            lblRealtimeTitle.Name = "lblRealtimeTitle";
            lblRealtimeTitle.Size = new Size(1012, 28);
            lblRealtimeTitle.TabIndex = 1;
            lblRealtimeTitle.Text = "实时数据";
            lblRealtimeTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelRegister
            // 
            panelRegister.BackColor = Color.FromArgb(242, 245, 250);
            panelRegister.Controls.Add(cardRegister);
            panelRegister.Dock = DockStyle.Fill;
            panelRegister.Location = new Point(18, 16);
            panelRegister.Name = "panelRegister";
            panelRegister.Size = new Size(1044, 716);
            panelRegister.TabIndex = 0;
            // 
            // cardRegister
            // 
            cardRegister.Controls.Add(dgvTags);
            cardRegister.Controls.Add(panelRegistertoolbar);
            cardRegister.Dock = DockStyle.Fill;
            cardRegister.Location = new Point(0, 0);
            cardRegister.Name = "cardRegister";
            cardRegister.Padding = new Padding(16, 14, 16, 16);
            cardRegister.Size = new Size(1044, 716);
            cardRegister.TabIndex = 0;
            // 
            // dgvTags
            // 
            dgvTags.AllowUserToAddRows = false;
            dgvTags.AllowUserToDeleteRows = false;
            dgvTags.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTags.BackgroundColor = Color.White;
            dgvTags.BorderStyle = BorderStyle.None;
            dgvTags.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTags.Columns.AddRange(new DataGridViewColumn[] { colTagName, colTagDevice, colTagAddr, colTagFunc, colTagType, colTagOrder, colTagScale, colTagOffset, colTagUnit, colTagDec, colTagEnable });
            dgvTags.Dock = DockStyle.Fill;
            dgvTags.Location = new Point(16, 70);
            dgvTags.Name = "dgvTags";
            dgvTags.Size = new Size(1012, 630);
            dgvTags.TabIndex = 0;
            dgvTags.DataError += dgvTags_DataError;
            // 
            // colTagName
            // 
            colTagName.DataPropertyName = "Name";
            colTagName.FillWeight = 150F;
            colTagName.HeaderText = "点位名称";
            colTagName.MinimumWidth = 6;
            colTagName.Name = "colTagName";
            // 
            // colTagDevice
            // 
            colTagDevice.DataPropertyName = "BindDeviceName";
            colTagDevice.FillWeight = 135F;
            colTagDevice.HeaderText = "所属设备";
            colTagDevice.MinimumWidth = 6;
            colTagDevice.Name = "colTagDevice";
            // 
            // colTagAddr
            // 
            colTagAddr.DataPropertyName = "Address";
            colTagAddr.FillWeight = 80F;
            colTagAddr.HeaderText = "地址";
            colTagAddr.MinimumWidth = 6;
            colTagAddr.Name = "colTagAddr";
            // 
            // colTagFunc
            // 
            colTagFunc.DataPropertyName = "FunctionCode";
            colTagFunc.FillWeight = 95F;
            colTagFunc.HeaderText = "功能码";
            colTagFunc.Items.AddRange(new object[] { "03", "04" });
            colTagFunc.MinimumWidth = 6;
            colTagFunc.Name = "colTagFunc";
            // 
            // colTagType
            // 
            colTagType.DataPropertyName = "DataType";
            colTagType.FillWeight = 115F;
            colTagType.HeaderText = "数据类型";
            colTagType.Items.AddRange(new object[] { "Int16", "UInt16", "Float32" });
            colTagType.MinimumWidth = 6;
            colTagType.Name = "colTagType";
            // 
            // colTagOrder
            // 
            colTagOrder.DataPropertyName = "WordOrder";
            colTagOrder.FillWeight = 105F;
            colTagOrder.HeaderText = "字序";
            colTagOrder.Items.AddRange(new object[] { "ABCD", "CDAB" });
            colTagOrder.MinimumWidth = 6;
            colTagOrder.Name = "colTagOrder";
            // 
            // colTagScale
            // 
            colTagScale.DataPropertyName = "Scale";
            colTagScale.FillWeight = 80F;
            colTagScale.HeaderText = "系数";
            colTagScale.MinimumWidth = 6;
            colTagScale.Name = "colTagScale";
            colTagScale.Resizable = DataGridViewTriState.True;
            colTagScale.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTagOffset
            // 
            colTagOffset.DataPropertyName = "Offset";
            colTagOffset.FillWeight = 80F;
            colTagOffset.HeaderText = "偏移";
            colTagOffset.MinimumWidth = 6;
            colTagOffset.Name = "colTagOffset";
            colTagOffset.Resizable = DataGridViewTriState.True;
            colTagOffset.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTagUnit
            // 
            colTagUnit.DataPropertyName = "Unit";
            colTagUnit.FillWeight = 80F;
            colTagUnit.HeaderText = "单位";
            colTagUnit.MinimumWidth = 6;
            colTagUnit.Name = "colTagUnit";
            // 
            // colTagDec
            // 
            colTagDec.DataPropertyName = "Decimals";
            colTagDec.FillWeight = 80F;
            colTagDec.HeaderText = "小数位";
            colTagDec.MinimumWidth = 6;
            colTagDec.Name = "colTagDec";
            // 
            // colTagEnable
            // 
            colTagEnable.DataPropertyName = "Enabled";
            colTagEnable.FalseValue = false;
            colTagEnable.FillWeight = 70F;
            colTagEnable.HeaderText = "启用";
            colTagEnable.MinimumWidth = 6;
            colTagEnable.Name = "colTagEnable";
            colTagEnable.SortMode = DataGridViewColumnSortMode.NotSortable;
            colTagEnable.TrueValue = true;
            // 
            // panelRegistertoolbar
            // 
            panelRegistertoolbar.BackColor = Color.White;
            panelRegistertoolbar.Controls.Add(lblRegisterTitle);
            panelRegistertoolbar.Controls.Add(btnsavetag);
            panelRegistertoolbar.Controls.Add(btndeletetag);
            panelRegistertoolbar.Controls.Add(btnnewaddtag);
            panelRegistertoolbar.Dock = DockStyle.Top;
            panelRegistertoolbar.Location = new Point(16, 14);
            panelRegistertoolbar.Name = "panelRegistertoolbar";
            panelRegistertoolbar.Size = new Size(1012, 56);
            panelRegistertoolbar.TabIndex = 1;
            // 
            // lblRegisterTitle
            // 
            lblRegisterTitle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblRegisterTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblRegisterTitle.Location = new Point(0, 10);
            lblRegisterTitle.Name = "lblRegisterTitle";
            lblRegisterTitle.Size = new Size(360, 36);
            lblRegisterTitle.TabIndex = 3;
            lblRegisterTitle.Text = "点位（寄存器）配置";
            lblRegisterTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnsavetag
            // 
            btnsavetag.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnsavetag.Location = new Point(904, 10);
            btnsavetag.Name = "btnsavetag";
            btnsavetag.Radius = 8;
            btnsavetag.Size = new Size(100, 36);
            btnsavetag.TabIndex = 2;
            btnsavetag.Text = "保存";
            btnsavetag.Variant = ButtonVariant.Primary;
            btnsavetag.Click += btnsavetag_Click;
            // 
            // btndeletetag
            // 
            btndeletetag.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btndeletetag.Location = new Point(808, 10);
            btndeletetag.Name = "btndeletetag";
            btndeletetag.Radius = 8;
            btndeletetag.Size = new Size(88, 36);
            btndeletetag.TabIndex = 1;
            btndeletetag.Text = "删除";
            btndeletetag.Variant = ButtonVariant.Secondary;
            btndeletetag.Click += btndeletetag_Click;
            // 
            // btnnewaddtag
            // 
            btnnewaddtag.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnnewaddtag.Location = new Point(712, 10);
            btnnewaddtag.Name = "btnnewaddtag";
            btnnewaddtag.Radius = 8;
            btnnewaddtag.Size = new Size(88, 36);
            btnnewaddtag.TabIndex = 0;
            btnnewaddtag.Text = "新增";
            btnnewaddtag.Variant = ButtonVariant.Secondary;
            btnnewaddtag.Click += btnnewaddtag_Click;
            // 
            // panelDevice
            // 
            panelDevice.BackColor = Color.FromArgb(242, 245, 250);
            panelDevice.Controls.Add(cardDevice);
            panelDevice.Dock = DockStyle.Fill;
            panelDevice.Location = new Point(18, 16);
            panelDevice.Name = "panelDevice";
            panelDevice.Size = new Size(1044, 716);
            panelDevice.TabIndex = 0;
            // 
            // cardDevice
            // 
            cardDevice.Controls.Add(dgvDevices);
            cardDevice.Controls.Add(panelDeviceToolbar);
            cardDevice.Dock = DockStyle.Fill;
            cardDevice.Location = new Point(0, 0);
            cardDevice.Name = "cardDevice";
            cardDevice.Padding = new Padding(16, 14, 16, 16);
            cardDevice.Size = new Size(1044, 716);
            cardDevice.TabIndex = 0;
            // 
            // dgvDevices
            // 
            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.BackgroundColor = Color.White;
            dgvDevices.BorderStyle = BorderStyle.None;
            dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDevices.Columns.AddRange(new DataGridViewColumn[] { colDeviceName, colConnType, colPortName, colBaudRate, colIpAddress, colTcpPort, colSlaveId, Column6 });
            dgvDevices.Dock = DockStyle.Fill;
            dgvDevices.Location = new Point(16, 70);
            dgvDevices.Name = "dgvDevices";
            dgvDevices.Size = new Size(1012, 630);
            dgvDevices.TabIndex = 1;
            dgvDevices.CellBeginEdit += dgvDevices_CellBeginEdit;
            dgvDevices.CellFormatting += dgvDevices_CellFormatting;
            dgvDevices.DataError += dgvDevices_DataError;
            // 
            // colDeviceName
            // 
            colDeviceName.DataPropertyName = "Name";
            colDeviceName.HeaderText = "设备名称";
            colDeviceName.MinimumWidth = 6;
            colDeviceName.Name = "colDeviceName";
            // 
            // colConnType
            // 
            colConnType.DataPropertyName = "ConnectionType";
            colConnType.HeaderText = "连接类型";
            colConnType.Items.AddRange(new object[] { "RTU", "TCP" });
            colConnType.MinimumWidth = 6;
            colConnType.Name = "colConnType";
            // 
            // colPortName
            // 
            colPortName.DataPropertyName = "PortName";
            colPortName.HeaderText = "串口名称";
            colPortName.MinimumWidth = 6;
            colPortName.Name = "colPortName";
            colPortName.Resizable = DataGridViewTriState.True;
            colPortName.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // colBaudRate
            // 
            colBaudRate.DataPropertyName = "BaudRate";
            colBaudRate.HeaderText = "波特率";
            colBaudRate.MinimumWidth = 6;
            colBaudRate.Name = "colBaudRate";
            // 
            // colIpAddress
            // 
            colIpAddress.DataPropertyName = "IpAddress";
            colIpAddress.HeaderText = "IP地址";
            colIpAddress.MinimumWidth = 6;
            colIpAddress.Name = "colIpAddress";
            // 
            // colTcpPort
            // 
            colTcpPort.DataPropertyName = "TcpPort";
            colTcpPort.HeaderText = "TCP端口";
            colTcpPort.MinimumWidth = 6;
            colTcpPort.Name = "colTcpPort";
            // 
            // colSlaveId
            // 
            colSlaveId.DataPropertyName = "SlaveId";
            colSlaveId.HeaderText = "从站地址";
            colSlaveId.MinimumWidth = 6;
            colSlaveId.Name = "colSlaveId";
            // 
            // Column6
            // 
            Column6.DataPropertyName = "ScanIntervalMs";
            Column6.HeaderText = "采集频率";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            // 
            // panelDeviceToolbar
            // 
            panelDeviceToolbar.BackColor = Color.White;
            panelDeviceToolbar.Controls.Add(lblDeviceTitle);
            panelDeviceToolbar.Controls.Add(btnsave);
            panelDeviceToolbar.Controls.Add(btndelete);
            panelDeviceToolbar.Controls.Add(btnnewadd);
            panelDeviceToolbar.Dock = DockStyle.Top;
            panelDeviceToolbar.Location = new Point(16, 14);
            panelDeviceToolbar.Name = "panelDeviceToolbar";
            panelDeviceToolbar.Size = new Size(1012, 56);
            panelDeviceToolbar.TabIndex = 0;
            // 
            // lblDeviceTitle
            // 
            lblDeviceTitle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblDeviceTitle.ForeColor = Color.FromArgb(31, 41, 55);
            lblDeviceTitle.Location = new Point(0, 10);
            lblDeviceTitle.Name = "lblDeviceTitle";
            lblDeviceTitle.Size = new Size(360, 36);
            lblDeviceTitle.TabIndex = 3;
            lblDeviceTitle.Text = "设备列表";
            lblDeviceTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnsave
            // 
            btnsave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnsave.Location = new Point(904, 10);
            btnsave.Name = "btnsave";
            btnsave.Radius = 8;
            btnsave.Size = new Size(100, 36);
            btnsave.TabIndex = 2;
            btnsave.Text = "保存配置";
            btnsave.Variant = ButtonVariant.Primary;
            btnsave.Click += btnsave_Click;
            // 
            // btndelete
            // 
            btndelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btndelete.Location = new Point(808, 10);
            btndelete.Name = "btndelete";
            btndelete.Radius = 8;
            btndelete.Size = new Size(88, 36);
            btndelete.TabIndex = 1;
            btndelete.Text = "删除";
            btndelete.Variant = ButtonVariant.Secondary;
            btndelete.Click += btndelete_Click;
            // 
            // btnnewadd
            // 
            btnnewadd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnnewadd.Location = new Point(712, 10);
            btnnewadd.Name = "btnnewadd";
            btnnewadd.Radius = 8;
            btnnewadd.Size = new Size(88, 36);
            btnnewadd.TabIndex = 0;
            btnnewadd.Text = "新增";
            btnnewadd.Variant = ButtonVariant.Secondary;
            btnnewadd.Click += btnnewadd_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(242, 245, 250);
            ClientSize = new Size(1280, 820);
            Controls.Add(panelMain);
            Controls.Add(panelLeft);
            Controls.Add(panelTop);
            DoubleBuffered = true;
            Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            MinimumSize = new Size(1180, 760);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Modbus 数据采集系统";
            Load += MainForm_Load;
            panelTop.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelNavFooter.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelReport.ResumeLayout(false);
            tlpReport.ResumeLayout(false);
            cardReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            cardStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStatistics).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            inputHostPath.ResumeLayout(false);
            inputHostPath.PerformLayout();
            panelMonitor.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainerChart.Panel1.ResumeLayout(false);
            splitContainerChart.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerChart).EndInit();
            splitContainerChart.ResumeLayout(false);
            cardChart.ResumeLayout(false);
            cardCurves.ResumeLayout(false);
            cardRealtime.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRealtime).EndInit();
            panelRegister.ResumeLayout(false);
            cardRegister.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTags).EndInit();
            panelRegistertoolbar.ResumeLayout(false);
            panelDevice.ResumeLayout(false);
            cardDevice.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
            panelDeviceToolbar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Panel panelTopDivider;
        private LogoMark logoMark1;
        private Label lblBrand;
        private Label lblBrandSub;
        private PillLabel lblStatus;
        private RoundedButton btnStop;
        private RoundedButton btnStart;
        private Panel panelLeft;
        private Label lblMenu;
        private NavButton btnNavReport;
        private NavButton btnNavMonitor;
        private NavButton btnNavRegister;
        private NavButton btnNavDevice;
        private Panel panelNavFooter;
        private SkinSwitcher skinSwitcher1;
        private Label lblSkin;
        private Label lblVersion;
        private Panel panelMain;
        private Panel panelReport;
        private TableLayoutPanel tlpReport;
        private PanelCard cardReport;
        private Label lblReportTitle;
        private DataGridView dgvReport;
        private PanelCard cardStats;
        private Label lblStatsTitle;
        private DataGridView dgvStatistics;
        private PanelCard panel3;
        private ThemedCheckBox chkAutoExport;
        private RoundedButton btnBrowsePath;
        private InputHost inputHostPath;
        private TextBox txtExportPath;
        private RoundedButton btndaochu;
        private RoundedButton btnrefresh;
        private Panel panelMonitor;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainerChart;
        private PanelCard cardChart;
        private ScottPlot.WinForms.FormsPlot formsPlot;
        private PanelCard cardCurves;
        private FlowLayoutPanel flowLayoutCurves;
        private Label lblCurves;
        private PanelCard cardRealtime;
        private DataGridView dgvRealtime;
        private DataGridViewTextBoxColumn colRtTag;
        private DataGridViewTextBoxColumn colRtValue;
        private DataGridViewTextBoxColumn colRtUnit;
        private DataGridViewTextBoxColumn colRtTime;
        private DataGridViewTextBoxColumn colRtStatus;
        private Label lblRealtimeTitle;
        private Panel panelRegister;
        private PanelCard cardRegister;
        private DataGridView dgvTags;
        private DataGridViewTextBoxColumn colTagName;
        private DataGridViewComboBoxColumn colTagDevice;
        private DataGridViewTextBoxColumn colTagAddr;
        private DataGridViewComboBoxColumn colTagFunc;
        private DataGridViewComboBoxColumn colTagType;
        private DataGridViewComboBoxColumn colTagOrder;
        private DataGridViewTextBoxColumn colTagScale;
        private DataGridViewTextBoxColumn colTagOffset;
        private DataGridViewTextBoxColumn colTagUnit;
        private DataGridViewTextBoxColumn colTagDec;
        private DataGridViewCheckBoxColumn colTagEnable;
        private Panel panelRegistertoolbar;
        private Label lblRegisterTitle;
        private RoundedButton btnsavetag;
        private RoundedButton btndeletetag;
        private RoundedButton btnnewaddtag;
        private Panel panelDevice;
        private PanelCard cardDevice;
        private DataGridView dgvDevices;
        private DataGridViewTextBoxColumn colDeviceName;
        private DataGridViewComboBoxColumn colConnType;
        private DataGridViewComboBoxColumn colPortName;
        private DataGridViewTextBoxColumn colBaudRate;
        private DataGridViewTextBoxColumn colIpAddress;
        private DataGridViewTextBoxColumn colTcpPort;
        private DataGridViewTextBoxColumn colSlaveId;
        private DataGridViewTextBoxColumn Column6;
        private Panel panelDeviceToolbar;
        private Label lblDeviceTitle;
        private RoundedButton btnsave;
        private RoundedButton btndelete;
        private RoundedButton btnnewadd;
    }
}
