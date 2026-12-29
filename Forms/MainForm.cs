using ModbusAcquisitionSystem.Models;
using ModbusAcquisitionSystem.Services;
using ModbusAcquisitionSystem.UI;
using ScottPlot.Plottables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO.Ports;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace ModbusAcquisitionSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            // 统一视觉规范 + 还原上次选择的皮肤
            Skin.Apply(Skin.Load(), this);
            skinSwitcher1.Kind = Skin.Current;
            skinSwitcher1.SkinSelected += kind =>
            {
                Skin.Apply(kind, this);
                skinSwitcher1.Kind = Skin.Current;
            };

            // 1. 实例化采集引擎
            _engine = new PollingEngine();

            // 2. 绑定底层采集回调事件（事件携带会话号，过期会话直接丢弃）
            _engine.OnSample += Engine_OnSample;
            _engine.OnStatus += Engine_OnStatus;

            // 全局 UI 异常兜底：避免非法配置等边界在异步回调里直接终止进程
            Application.ThreadException += (s, ex) =>
            {
                AppendLog("界面异常：" + ex.Exception.Message);
                MessageBox.Show("操作未完成：" + ex.Exception.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            // 3. 初始化 UI 刷新定时器
            _uiTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _uiTimer.Tick += UiTimer_Tick;
            // 添加十字光标
            CreateCrosshair(); // 十字光标
            // 绑定鼠标移动事件
            formsPlot.MouseMove += FormsPlot_MouseMove;

            // 曲线勾选列表随面板宽度自适应
            flowLayoutCurves.Resize += (s, e) => ResizeCurveToggles();
            // 报表工具栏按实际宽度重排，避免高 DPI/窄窗口下自动导出复选框越界
            panel3.Resize += (s, e) => LayoutReportToolbar();
            LayoutReportToolbar();

            // 设备改名后同步点位归属、刷新状态下拉选项
            dgvDevices.CellValueChanged += dgvDevices_CellValueChanged;
            // 点位表：采集中只允许查看，不允许直接改地址/类型/归属（必须停止后保存）
            dgvTags.CellBeginEdit += (s, e) =>
            {
                if (IsConfigLocked)
                {
                    e.Cancel = true;
                    ShowStatusHint("采集启动/运行/停止期间点位配置已锁定；请先停止采集", 3000);
                }
            };
            dgvDevices.RowsRemoved += dgvDevices_RowsRemoved;
            // 复选框点击后立即提交，否则“启用”要等失去焦点才通知引擎
            dgvDevices.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvDevices.IsCurrentCellDirty && dgvDevices.CurrentCell is DataGridViewCheckBoxCell)
                    dgvDevices.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
        }

        /// <summary>
        /// 按设备列表构成切换设备表列显隐：
        /// 全 RTU 只显示串口/波特率，全 TCP 只显示 IP/端口/模式，混合则全部显示（无效列按行灰度）。
        /// 混合列表下表头不随选中行翻转，语义由每行「TCP模式」列说明。
        /// </summary>
        private void ApplyDeviceColumns()
        {
            if (dgvDevices.Columns["colPortName"] == null) return;

            bool anyRtu = _deviceList.Any(d => d.IsRtu);
            bool anyTcp = _deviceList.Any(d => d.ConnectionType == "TCP");
            if (!anyRtu && !anyTcp) { anyRtu = true; anyTcp = true; } // 空表/新建前：两组都显示方便填写

            // 隐藏列前先把 CurrentCell 移出即将隐藏的列，避免 WinForms 抛"当前单元格不可见"
            var cur = dgvDevices.CurrentCell;
            if (cur != null)
            {
                string curCol = dgvDevices.Columns[cur.ColumnIndex].Name;
                bool hiding = (!anyTcp && (curCol == "colIpAddress" || curCol == "colTcpPort" || curCol == "colTcpMode"))
                           || (!anyRtu && (curCol == "colPortName" || curCol == "colBaudRate"));
                if (hiding)
                {
                    dgvDevices.CurrentCell = dgvDevices.Rows[cur.RowIndex].Cells["colDeviceName"];
                }
            }

            SetColumnVisible(dgvDevices, "colPortName", anyRtu);
            SetColumnVisible(dgvDevices, "colBaudRate", anyRtu);
            SetColumnVisible(dgvDevices, "colIpAddress", anyTcp);
            SetColumnVisible(dgvDevices, "colTcpPort", anyTcp);
            SetColumnVisible(dgvDevices, "colTcpMode", anyTcp);
        }

        private static void SetColumnVisible(DataGridView grid, string name, bool visible)
        {
            if (grid.Columns.Contains(name)) grid.Columns[name]!.Visible = visible;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 清理完成前，即使用户再次点 X / 系统再次发关闭消息，也不能直接放行
            if (!_closeCleanupDone)
            {
                bool needsAsyncCleanup = _isCollecting || _isStarting || _isStopping || _engine.IsRunning;
                if (needsAsyncCleanup)
                {
                    e.Cancel = true;
                    if (!_isClosing)
                    {
                        _isClosing = true;
                        _ = CloseAfterStopAsync();
                    }
                    return;
                }
            }

            _uiTimer?.Stop();
            if (_engine != null)
            {
                _engine.OnSample -= Engine_OnSample;
                _engine.OnStatus -= Engine_OnStatus;
            }
            _closeCleanupDone = true;
            base.OnFormClosing(e);
        }

        private async Task CloseAfterStopAsync()
        {
            Exception? failure = null;
            try
            {
                // 不设超时：启动内部的引擎停止有 8 秒上限，UI 初始化均为同步操作。
                // 若提前关窗，启动续体仍可能操作正在释放的控件，因此必须等它真正结束。
                if (_startTask != null) await _startTask;
            }
            catch (Exception ex) { failure = ex; }

            try
            {
                // 若用户刚点停止又立刻关窗，复用同一个停止任务，避免提前关闭丢失尾部数据
                if (_stopTask is { IsCompleted: false } stopTask) await stopTask;
                if (_isCollecting || _engine.IsRunning)
                    await StopCollectionAsync(runAutoExport: true);
            }
            catch (Exception ex) { failure ??= ex; }

            if (failure != null)
                MessageBox.Show("关闭前停止/保存失败：" + failure.Message, "提示");

            _closeCleanupDone = true;
            _uiTimer?.Stop();
            this.Close();
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // 标题栏深色必须在窗体真正显示后设置，Load 里设会被系统重置
            Skin.ApplyTitleBar(this);
        }

        /// <summary>创建（或重建）十字光标。Plot.Clear() 会把已有的光标一起清掉。</summary>
        private void CreateCrosshair()
        {
            _crosshair = formsPlot.Plot.Add.Crosshair(0, 0);
            _crosshair.IsVisible = false;
            _crosshair.LineColor = ScottPlot.Color.FromColor(Theme.Crosshair);
            _crosshair.LineWidth = 1;
            _crosshair.LinePattern = ScottPlot.LinePattern.Dashed;
        }

        private BindingList<TagConfig> _allTags = new();
        private BindingList<DeviceConfig> _deviceList = new();
        private BindingList<RealtimeRow> _rtRows = new BindingList<RealtimeRow>();
        private System.Windows.Forms.Timer _uiTimer;
        // 用于 ScottPlot 的数据缓存池（字典：点位名 -> 数据数组）
        private Dictionary<string, List<double>> _plotYData = new Dictionary<string, List<double>>();
        // 字典：点位全名 -> X轴数据列表（时间，存为 OADate 格式方便绘图）
        private Dictionary<string, List<double>> _plotXData = new Dictionary<string, List<double>>();

        private const int MAX_POINTS = 36000; // 最多保留 36000 个点（约 600 分钟数据，视采集频率而定）

        private PollingEngine _engine;
        private bool _isCollecting;
        private bool _isStopping;
        private bool _isStarting;
        private bool _isClosing;
        private bool _closeCleanupDone;
        private Task? _startTask;
        private Task? _stopTask;
        private string _sessionId = "";
        // 会话数据批次：后台事件只入队，UI 定时器批量消费，避免每样本 BeginInvoke 积压
        private readonly System.Collections.Concurrent.ConcurrentQueue<SampleEventArgs> _pendingSamples = new();
        private readonly System.Collections.Concurrent.ConcurrentQueue<DeviceStatusEventArgs> _pendingStatus = new();
        private long _droppedSamples; // 背压丢弃计数：后台累加，UI 线程汇报并清零
        // 字典：点位全名 -> ScottPlot 的曲线对象
        private Dictionary<string, ScottPlot.Plottables.Scatter> _scatterMap = new Dictionary<string, ScottPlot.Plottables.Scatter>();
        private ScottPlot.Plottables.Crosshair? _crosshair;
        private ToolTip _toolTip = new ToolTip(); // WinForms 自带的提示框
        private List<HistoryRecord> _historyData = new List<HistoryRecord>();
        private DateTime _collectionStartTime;
        // 历史淘汰改为批量，避免每条都在 UI 线程搬运整个 List
        private const int HISTORY_TRIM_BATCH = 500;

        // 启动时配置损坏/IO失败：界面为空，任何“保存”都必须再次确认，防止空列表覆盖现场
        private bool _configLoadBlocked;
        // 配置绑定/联动同步期间置真，屏蔽表格联动事件，防止死循环与误触发
        private bool _isBindingConfig;
        // 设备名编辑前的旧值，用于改名后同步点位归属
        private string? _editingDeviceOldName;

        // 顶部状态胶囊的临时提示（几秒后自动回到“待机”）
        private System.Windows.Forms.Timer? _statusHintTimer;
        private string _statusHintText = "";

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 版本号单一来源：csproj 的 <Version>
            var ver = typeof(MainForm).Assembly.GetName().Version;
            if (ver != null) lblVersion.Text = $"Modbus 采集 · v{ver.ToString(3)}";

            // 窗体句柄此时已创建：补一次皮肤（含深色标题栏），并同步换肤器选中态
            Skin.Apply(Skin.Current, this, persist: false);
            skinSwitcher1.Kind = Skin.Current;

            // 表格统一样式（表头、行高、选中色、斑马纹）
            Theme.StyleGrid(dgvDevices);
            Theme.StyleGrid(dgvTags);
            Theme.StyleGrid(dgvRealtime);
            dgvRealtime.AutoGenerateColumns = false; // 使用设计好的列，避免多出 IsError 列
            Theme.StyleGrid(dgvReport);
            Theme.StyleGrid(dgvStatistics);

            // 尝试加载配置（区分首次运行、合法空配置和损坏/读取失败）
            var loadResult = ConfigManager.LoadConfigWithStatus();
            var devices = loadResult.Devices;
            // 默认显示设备配置页面，并高亮对应按钮
            SwitchPanel(panelDevice, btnNavDevice);

            bool isFirstRun = loadResult.Status == ConfigManager.LoadStatus.Missing;
            bool loadFailed = loadResult.Status is ConfigManager.LoadStatus.Corrupt or ConfigManager.LoadStatus.IoError;
            _configLoadBlocked = loadFailed;
            if (loadFailed)
            {
                // 绝不生成默认配置覆盖坏文件：保留现场，由用户决定恢复/另存
                string backup = string.IsNullOrEmpty(loadResult.BackupPath) ? "（备份失败，请立即手动复制 config.json）" : loadResult.BackupPath;
                ShowStatusHint("配置读取失败 · 未覆盖原文件", 12000);
                MessageBox.Show(
                    $"config.json 未能读取，原文件未被覆盖，也不会自动生成测试设备。\n\n备份位置：{backup}\n错误：{loadResult.Error}\n\n请修正/恢复配置后重启程序。",
                    "配置加载失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                devices = new List<DeviceConfig>();
            }
            else if (isFirstRun)
            {
                //  如果没有配置，自动生成一个测试设备（包含 RTU 和 TCP 的配置）
                devices = new List<DeviceConfig>
                {
                    new DeviceConfig
                    {
                        Name = "测试TCP设备",
                        ConnectionType = "TCP",
                        IpAddress = "127.0.0.1",
                        TcpPort = 502,
                        SlaveId = 1,
                        Tags = new List<TagConfig>
                        {
                            new TagConfig { Name = "测试湿度", Address = 0, DataType = "Float32", WordOrder = "CDAB", Scale = 1, Offset = 0 },
                            new TagConfig { Name = "测试温度", Address = 2, DataType = "Float32", WordOrder = "CDAB", Scale = 0.1, Offset = 0 }
                        }
                    }
                };

                //  保存生成 JSON（失败不阻断启动，运行时保存时会提示错误）
                try { ConfigManager.SaveConfig(devices); } catch { }
            }

            _deviceList = new BindingList<DeviceConfig>(devices);
            // 【关键修复】：遍历一遍，强行给没 Tags 的设备塞一个空列表
            foreach (var dev in _deviceList)
            {
                if (dev.Tags == null)
                {
                    dev.Tags = new List<TagConfig>();
                }
            }

            _isBindingConfig = true;
            try
            {

            // 先填好“串口名称”下拉列的候选项，再绑定数据源：
            // 反过来的话，绑定那一刻列表还是空的，已存的串口名会被解析成空值
            string[] ports = SerialPort.GetPortNames();
            colPortName.Items.Clear();
            colPortName.Items.AddRange(ports);

            // 配置里存的串口可能已不在本机（拔掉了），补进候选项，避免绑定时报单元格数据错误
            foreach (var dev in _deviceList)
            {
                if (!string.IsNullOrWhiteSpace(dev.PortName) && !colPortName.Items.Contains(dev.PortName))
                {
                    colPortName.Items.Add(dev.PortName);
                }
            }

            dgvDevices.DataSource = _deviceList;

            // 加载结果用顶部状态胶囊提示，不再用阻塞式弹窗（否则会卡住 Load 后半段）
            ShowStatusHint(isFirstRun
                ? $"首次运行 · 已生成默认配置（{devices.Count} 个设备）"
                : loadFailed ? "配置读取失败 · 请查看弹窗" : $"配置已加载 · {devices.Count} 个设备");

            if (!loadFailed)
            {
                var loadIssues = ConfigValidator.Validate(devices, forStart: false);
                if (loadIssues.Count > 0)
                {
                    string text = string.Join("\n", loadIssues.Take(12).Select(i => "• " + i.Display));
                    if (loadIssues.Count > 12) text += $"\n……共 {loadIssues.Count} 项";
                    AppendLog($"配置校验发现 {loadIssues.Count} 项问题");
                    MessageBox.Show("配置中有以下问题，采集前请修正：\n\n" + text,
                        "配置需要检查", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // 绑定 dgvTags
            // 1. 准备一个全局点位列表
            var allTagsList = new List<TagConfig>();

            // 2. 遍历所有设备，把它们的点位全掏出来
            foreach (var device in _deviceList)
            {
                if (device.Tags == null) device.Tags = new List<TagConfig>();
                foreach (var tag in device.Tags)
                {
                    tag.BindDeviceName = device.Name; // 标记这个点位属于谁
                    allTagsList.Add(tag);
                }
            }

            // 3. 绑定到表格
            _allTags = new BindingList<TagConfig>(allTagsList);
            dgvTags.DataSource = _allTags;

            // 4. 设置“所属设备”下拉框的选项
            RefreshTagDeviceOptions();

            // 5.默认目录设为 程序运行目录下的Excel文件夹
            txtExportPath.Text = Path.Combine(Application.StartupPath, "ExcelData");

            // 6.设备表列显隐按首行连接类型初始化
            ApplyDeviceColumns();
            }
            finally
            {
                _isBindingConfig = false;
            }
        }

        /// <summary>刷新点位表“所属设备”下拉候选项（跟随设备增删改名）。</summary>
        private void RefreshTagDeviceOptions()
        {
            if (dgvTags.Columns["colTagDevice"] is not DataGridViewComboBoxColumn col) return;
            col.Items.Clear();
            foreach (var dev in _deviceList)
            {
                col.Items.Add(dev.Name);
            }
        }

        /// <summary>在顶部状态胶囊里显示一条临时提示，超时后自动恢复为“待机”，不阻塞界面。</summary>
        private void ShowStatusHint(string text, int milliseconds = 5000)
        {
            _statusHintText = text;
            lblStatus.Text = text;

            if (_statusHintTimer == null)
            {
                _statusHintTimer = new System.Windows.Forms.Timer();
                _statusHintTimer.Tick += StatusHintTimer_Tick;
            }

            _statusHintTimer.Stop();
            _statusHintTimer.Interval = milliseconds;
            _statusHintTimer.Start();
        }

        private void StatusHintTimer_Tick(object? sender, EventArgs e)
        {
            _statusHintTimer?.Stop();
            // 如果期间状态已被覆盖，就不要把提示盖回去；恢复到真实采集状态而不是写死“待机”
            if (lblStatus.Text == _statusHintText)
            {
                lblStatus.Text = ComputeCollectStatus();
            }
        }

        /// <summary>按设备真实连接情况聚合顶部状态，采集引擎在跑 ≠ 设备在线。</summary>
        private string ComputeCollectStatus()
        {
            if (!_isCollecting) return "待机 (已停止)";
            var devs = _deviceList.Where(d => d.Enabled).ToList();
            int online = devs.Count(d => d.Status is "已连接" or "已重新连接");
            if (devs.Count == 0) return "采集中 (无启用设备)";
            if (online == 0) return "采集异常：设备全部离线";
            return online < devs.Count ? $"采集中 ({online}/{devs.Count} 台设备在线)" : "采集中 (设备全部在线)";
        }

        // 统一处理页面切换的方法
        private void SwitchPanel(Panel targetPanel, Button activeBtn)
        {
            // 1. 隐藏所有内容面板
            panelDevice.Visible = false;
            panelRegister.Visible = false;
            panelMonitor.Visible = false;
            panelReport.Visible = false;

            // 2. 显示目标面板，并将其置于顶层（防止被意外遮挡）
            targetPanel.Visible = true;
            targetPanel.BringToFront();

            // 3. 左侧导航高亮（选中项 = 主色胶囊底 + 加粗）
            Theme.SetActiveNav(panelLeft, activeBtn);
        }
        // 四个页面切换方法
        private void btnNavDevice_Click(object sender, EventArgs e)
        {
            SwitchPanel(panelDevice, btnNavDevice);
        }

        private void btnNavRegister_Click(object sender, EventArgs e)
        {
            SwitchPanel(panelRegister, btnNavRegister);
        }

        private void btnNavMonitor_Click(object sender, EventArgs e)
        {
            SwitchPanel(panelMonitor, btnNavMonitor);
        }

        private void btnNavReport_Click(object sender, EventArgs e)
        {
            SwitchPanel(panelReport, btnNavReport);
        }
        private bool IsConfigLocked => _isCollecting || _isStarting || _isStopping;

        private bool EnsureConfigEditable()
        {
            if (!IsConfigLocked) return true;
            MessageBox.Show("采集启动/运行/停止期间不能修改设备/点位结构或归属。\n请先停止采集，修改后再启动。", "请先停止采集",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        /// <summary>坏配置/IO 失败后，当前表格不是原配置；显式保存前必须再次确认覆盖。</summary>
        private bool ConfirmConfigOverwrite()
        {
            if (!_configLoadBlocked) return true;
            return MessageBox.Show(
                "启动时原 config.json 未能读取，当前表格内容并不是原配置。\n\n保存会用当前内容覆盖原文件（损坏副本已另行备份）。\n确定继续保存吗？",
                "确认覆盖原配置", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
                == DialogResult.Yes;
        }

        //新增设备
        private void btnnewadd_Click(object sender, EventArgs e)
        {
            if (!EnsureConfigEditable()) return;
            // 关键：结束当前的单元格编辑，防止数据冲突
            dgvDevices.EndEdit();

            string baseName = "新设备";
            string name = baseName;
            int n = 2;
            while (_deviceList.Any(d => string.Equals(d.Name, name, StringComparison.Ordinal)))
                name = $"{baseName}{n++}";

            _deviceList.Add(new DeviceConfig
            {
                Name = name,
                ConnectionType = "RTU",
                PortName = "COM1",
                BaudRate = 9600,
                Tags = new List<TagConfig>() // 初始化空点位列表
            });

            // 选中最后一行并进入编辑模式
            dgvDevices.CurrentCell = dgvDevices.Rows[dgvDevices.Rows.Count - 1].Cells[0];
            dgvDevices.BeginEdit(true);

            // 新设备名要立刻出现在点位表“所属设备”下拉里，否则点位无法挂到新设备
            RefreshTagDeviceOptions();
            // 新行加入后按列表构成重算列显隐（如 TCP 列表里插入 RTU 行要显示串口列）
            ApplyDeviceColumns();
        }

        //删除设备
        private void btndelete_Click(object sender, EventArgs e)
        {
            if (!EnsureConfigEditable()) return;
            // 关键：结束当前的单元格编辑，防止数据冲突
            dgvDevices.EndEdit();

            if (dgvDevices.CurrentRow == null) return;

            // 获取绑定的对象并移除
            var deviceToRemove = dgvDevices.CurrentRow.DataBoundItem as DeviceConfig;
            if (deviceToRemove != null)
            {
                if (MessageBox.Show($"确定删除设备 {deviceToRemove.Name} 吗？\n该设备下的点位也会一并删除。", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    // 点位表里挂在该设备下的点位同步移除，避免变成“找不到所属设备”的孤儿点位
                    var orphanTags = _allTags
                        .Where(t => string.Equals(t.BindDeviceName, deviceToRemove.Name, StringComparison.Ordinal))
                        .ToList();
                    foreach (var t in orphanTags) _allTags.Remove(t);

                    _deviceList.Remove(deviceToRemove);
                }
            }
        }
        //保存设备
        private void btnsave_Click(object sender, EventArgs e)
        {
            if (!EnsureConfigEditable()) return;
            // 结束表格当前编辑，防止漏掉最后修改的数据
            dgvDevices.EndEdit();
            dgvDevices.CommitEdit(DataGridViewDataErrorContexts.Commit);

            var issues = ConfigValidator.Validate(_deviceList.ToList(), forStart: false);
            if (!ShowValidationIssues(issues)) return;
            if (!ConfirmConfigOverwrite()) return;

            // 将 BindingList 转换为 List 并保存
            try
            {
                ConfigManager.SaveConfig(_deviceList.ToList());
                _configLoadBlocked = false;
                MessageBox.Show("设备配置已保存到 config.json！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //RTU与TCP动态灰度
        private void dgvDevices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // 确保有数据，且不是表头
            if (dgvDevices.Rows[e.RowIndex].DataBoundItem is DeviceConfig device)
            {
                // 不用 colName，直接拿 DataPropertyName 判断
                string propName = dgvDevices.Columns[e.ColumnIndex].DataPropertyName;

                if (device.IsRtu && (propName == "IpAddress" || propName == "TcpPort"))
                {
                    // 当前连接方式下不生效的字段：淡底 + 灰字
                    e.CellStyle.BackColor = Theme.CellDisabledBg;
                    e.CellStyle.ForeColor = Theme.TextFaint;
                }
                else if (device.ConnectionType == "TCP" && (propName == "PortName" || propName == "BaudRate"))
                {
                    e.CellStyle.BackColor = Theme.CellDisabledBg;
                    e.CellStyle.ForeColor = Theme.TextFaint;
                }
                else
                {
                    e.CellStyle.BackColor = Theme.Surface;
                    e.CellStyle.ForeColor = Theme.Text;
                }
            }
        }

        private void dgvDevices_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            string propName = dgvDevices.Columns[e.ColumnIndex].DataPropertyName;
            // 稳定运行中只允许切换“启用”（单台急停/恢复）；启动/停止过渡期一律锁定
            bool canToggleEnabled = _isCollecting && !_isStarting && !_isStopping && propName == "Enabled";
            if (IsConfigLocked && !canToggleEnabled)
            {
                e.Cancel = true;
                ShowStatusHint("采集中仅可切换设备「启用」；其他修改请先停止采集", 3000);
                return;
            }
            // 判断当前准备编辑的列是不是“串口名称”列
            if (propName == "PortName")
            {
                var colPort = dgvDevices.Columns[e.ColumnIndex] as DataGridViewComboBoxColumn;
                if (colPort != null)
                {
                    // 保存当前选中的值
                    string? currentVal = dgvDevices.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();

                    // 重新获取最新的串口列表
                    string[] ports = SerialPort.GetPortNames();

                    colPort.Items.Clear();
                    colPort.Items.AddRange(ports);

                    // 如果之前的串口因为线被拔了不见了，防止报错
                    if (!colPort.Items.Contains(currentVal) && !string.IsNullOrEmpty(currentVal))
                    {
                        colPort.Items.Add(currentVal); // 把它加回去，防止数据源报错
                    }
                }
            }

            // 记录设备名编辑前的旧值，改名后用它同步点位归属
            if (dgvDevices.Columns[e.ColumnIndex].Name == "colDeviceName"
                && dgvDevices.Rows[e.RowIndex].DataBoundItem is DeviceConfig dev)
            {
                _editingDeviceOldName = dev.Name;
            }
        }

        private void dgvDevices_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isBindingConfig || e.RowIndex < 0) return;

            string colName = dgvDevices.Columns[e.ColumnIndex].Name;

            if (colName == "colDeviceName")
            {
                string? oldName = _editingDeviceOldName;
                _editingDeviceOldName = null;

                if (dgvDevices.Rows[e.RowIndex].DataBoundItem is DeviceConfig dev
                    && !string.IsNullOrWhiteSpace(oldName)
                    && !string.Equals(oldName, dev.Name, StringComparison.Ordinal))
                {
                    string newName = (dev.Name ?? "").Trim();

                    // 空名回退
                    if (newName.Length == 0)
                    {
                        RevertDeviceName(dev, oldName);
                        MessageBox.Show("设备名不能为空，已恢复原名。", "提示");
                        return;
                    }

                    // 重名回退：重名会让点位归属错并（保存时并入第一个同名设备）
                    if (_deviceList.Any(d => !ReferenceEquals(d, dev) && string.Equals(d.Name, newName, StringComparison.Ordinal)))
                    {
                        RevertDeviceName(dev, oldName);
                        MessageBox.Show($"设备名“{newName}”已存在，已恢复原名。", "提示");
                        return;
                    }

                    dev.Name = newName;

                    // 改名：把挂在这台设备下的点位一并改到新名下，避免保存点位时被丢弃
                    foreach (var tag in _allTags)
                    {
                        if (string.Equals(tag.BindDeviceName, oldName, StringComparison.Ordinal))
                        {
                            tag.BindDeviceName = newName;
                        }
                    }
                    RefreshTagDeviceOptions();
                    dgvTags.Invalidate(); // 点位表里“所属设备”文字同步刷新
                }
            }
            else if (colName == "colConnType" || colName == "colTcpMode")
            {
                // 连接类型/TCP模式切换后：无效列直接隐藏，表头语义跟着模式变
                ApplyDeviceColumns();
                dgvDevices.Invalidate();
            }
            else if (colName == "colDeviceEnable" && dgvDevices.Rows[e.RowIndex].DataBoundItem is DeviceConfig dev)
            {
                // 运行中勾选/取消立即生效（引擎在下一轮检查 Enabled，停用时主动断开）
                _engine.SetDeviceEnabled(dev.Id, dev.Enabled);
                dev.Status = dev.Enabled ? "未连接" : "已停用";
                foreach (var row in _rtRows)
                {
                    if (row.DeviceId != dev.Id) continue;
                    row.Status = dev.Enabled ? "等待采集..." : "已停用";
                    row.IsError = false;
                }
                AppendLog($"{dev.Name}：{(dev.Enabled ? "已启用，等待连接" : "已停用")}");
            }
        }

        private void dgvDevices_RowsRemoved(object? sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (_isBindingConfig) return;
            RefreshTagDeviceOptions();
            ApplyDeviceColumns();
        }

        /// <summary>设备改名校验失败时回滚名称（回滚期间屏蔽联动事件）。</summary>
        private void RevertDeviceName(DeviceConfig dev, string oldName)
        {
            _isBindingConfig = true;
            try { dev.Name = oldName; }
            finally { _isBindingConfig = false; }
            dgvDevices.Invalidate();
        }

        private void dgvDevices_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // 忽略由于下拉框没有匹配项导致的错误
            e.ThrowException = false;
        }

        private void dgvTags_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }



        private bool ShowValidationIssues(List<ConfigValidator.Issue> issues)
        {
            if (issues.Count == 0) return true;
            string text = string.Join("\n", issues.Take(15).Select(i => "• " + i.Display));
            if (issues.Count > 15) text += $"\n……共 {issues.Count} 项";
            MessageBox.Show("请先修正以下配置：\n\n" + text, "配置校验未通过",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void btnnewaddtag_Click(object sender, EventArgs e)
        {
            if (!EnsureConfigEditable()) return;
            dgvTags.EndEdit();

            // 刷新下拉选项：让 Load 之后新加的设备也能被选中
            RefreshTagDeviceOptions();

            // 默认归属给设备列表里的第一个设备（如果没有设备则提示）
            string defaultDeviceName = _deviceList.Count > 0 ? _deviceList[0].Name : "";
            if (string.IsNullOrEmpty(defaultDeviceName))
            {
                MessageBox.Show("请先配置至少一个设备！");
                return;
            }

            var newTag = new TagConfig
            {
                Name = "新点位",
                BindDeviceName = defaultDeviceName
            };

            _allTags.Add(newTag);

            // 选中最后一行
            dgvTags.CurrentCell = dgvTags.Rows[dgvTags.Rows.Count - 1].Cells["colTagName"];
            dgvTags.BeginEdit(true);
        }

        private void btndeletetag_Click(object sender, EventArgs e)
        {
            if (!EnsureConfigEditable()) return;
            if (dgvTags.CurrentRow == null) return;

            dgvTags.EndEdit();

            var tagToRemove = dgvTags.CurrentRow.DataBoundItem as TagConfig;
            if (tagToRemove != null)
            {
                if (MessageBox.Show($"确定删除点位 {tagToRemove.Name} 吗？", "确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _allTags.Remove(tagToRemove);
                }
            }
        }

        private void btnsavetag_Click(object sender, EventArgs e)
        {
            if (!EnsureConfigEditable()) return;
            dgvTags.EndEdit();
            dgvTags.CommitEdit(DataGridViewDataErrorContexts.Commit);

            // 先按归属分组（不改动现有设备 Tags），完整校验通过后才原子提交，失败保留编辑现场
            var assignment = new Dictionary<string, List<TagConfig>>(StringComparer.Ordinal);
            foreach (var d in _deviceList) assignment[d.Name.Trim()] = new List<TagConfig>();
            var orphans = new List<TagConfig>();
            foreach (var tag in _allTags)
            {
                string key = tag.BindDeviceName?.Trim() ?? "";
                if (assignment.TryGetValue(key, out var list)) list.Add(tag);
                else orphans.Add(tag);
            }
            if (orphans.Count > 0)
            {
                ShowValidationIssues(orphans.Select(t => new ConfigValidator.Issue(
                    t.BindDeviceName ?? "(无)", t.Name, "所属设备不存在")).ToList());
                return;
            }
            var issues = ConfigValidator.Validate(_deviceList.ToList(), forStart: false, assignment);
            if (!ShowValidationIssues(issues)) return;
            if (!ConfirmConfigOverwrite()) return;

            // 校验通过后一次性提交（与轮询快照 lock(device) 互斥）
            foreach (var device in _deviceList)
            {
                lock (device) device.Tags = assignment[device.Name.Trim()].ToList();
            }

            // 保存整个设备树
            try
            {
                ConfigManager.SaveConfig(_deviceList.ToList());
                _configLoadBlocked = false;
                MessageBox.Show("点位配置已保存！", "成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (_isStarting || _isStopping) return;
            // 同一个按钮兼任开始/停止：采集中再点就是停止
            if (_isCollecting) { await StopCollectionAsync(runAutoExport: true); return; }

            dgvDevices.EndEdit();
            dgvDevices.CommitEdit(DataGridViewDataErrorContexts.Commit);
            // 1. 先做前置校验，避免校验失败时残留定时器等半初始化状态
            //    只采集“启用”的设备，未勾选启用的设备不参与
            var devices = _deviceList.Where(d => d.Enabled).ToList();
            if (!devices.Any())
            {
                MessageBox.Show(_deviceList.Count == 0
                    ? "请先添加设备！"
                    : "没有启用的设备，请至少勾选一台设备的「启用」。");
                return;
            }

            // 启动前完整校验（含同串口冲突、非法小数位、重名等）
            var issues = ConfigValidator.Validate(_deviceList.ToList(), forStart: true);
            if (!ShowValidationIssues(issues)) return;

            // 上一轮历史未导出时，开始新会话前明确保护
            if (_historyData.Count > 0)
            {
                var confirm = MessageBox.Show(
                    $"开始新采集会清空当前 {_historyData.Count} 条历史记录。\n若需要保留，请先点“数据报表 → 导出”。\n\n是否继续？",
                    "清空上一轮数据？", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (confirm != DialogResult.Yes) return;
            }

            _startTask = StartCollectionAsync(devices);
            try { await _startTask; }
            finally { _startTask = null; }
        }

        private async Task StartCollectionAsync(List<DeviceConfig> devices)
        {
            _isStarting = true;
            btnStart.Enabled = false;
            btnStart.Text = "启动中…";
            try
            {
            // 等待旧任务真正退出，避免新旧轮询并存
            await _engine.StopAsync();

            _pendingSamples.Clear();
            _pendingStatus.Clear();
            _collectionStartTime = DateTime.Now;

            // 2. 清空并初始化实时表格。初始禁用设备也保留行，运行中启用时无需重建曲线。
            _rtRows.Clear();
            foreach (var dev in _deviceList)
            {
                if (dev.Tags == null || dev.Tags.Count == 0)
                    continue;
                // 只采集“启用”的点位，与轮询引擎的过滤保持一致
                foreach (var tag in dev.Tags.Where(t => t.Enabled))
                {
                    _rtRows.Add(new RealtimeRow
                    {
                        DeviceId = dev.Id,
                        TagId = tag.Id,
                        TagFullName = $"{dev.Name} - {tag.Name}",
                        Value = 0,
                        Unit = tag.Unit,
                        UpdateTime = "--",
                        Status = dev.Enabled ? "等待采集..." : "已停用",
                        IsError = false
                    });
                }
            }
            dgvRealtime.DataSource = _rtRows;
            dgvRealtime.AutoGenerateColumns = false; // 列已在设计器中建好，走 DataPropertyName 绑定

            // 3. 初始化曲线
            // 清空旧的图表和数据
            formsPlot.Plot.Clear();
            CreateCrosshair(); // Clear 会移除光标，这里补回来
            _plotYData.Clear();
            _plotXData.Clear();
            _scatterMap.Clear();
            DisposeCurveToggles();

            // 设置 X 轴底部显示为时间格式（ScottPlot 5 语法）
            formsPlot.Plot.Axes.DateTimeTicksBottom();
            Theme.StylePlot(formsPlot);

            int colorIndex = 0;
            // 统一使用主题曲线配色
            var winColors = Theme.ChartPalette;

            foreach (var row in _rtRows)
            {
                string key = row.TagId;
                // 创建空列表
                _plotYData[key] = new List<double>();
                _plotXData[key] = new List<double>();

                // 添加空的 Scatter，稍后动态喂数据
                var scatter = formsPlot.Plot.Add.Scatter(_plotXData[key], _plotYData[key]);
                scatter.LegendText = row.TagFullName;

                // 颜色设置（用你之前的代码）
                var currentColor = winColors[colorIndex % winColors.Length];
                scatter.Color = ScottPlot.Color.FromColor(currentColor);
                scatter.LineWidth = 2;
                scatter.MarkerSize = 0; // 纯曲线更清爽
                colorIndex++;

                _scatterMap[key] = scatter;

                // C. 动态生成右侧的曲线开关（色点 + 名称）
                CurveToggle chk = new CurveToggle();
                chk.Text = row.TagFullName;
                chk.Width = Math.Max(80, flowLayoutCurves.ClientSize.Width - 4);
                chk.Checked = true;

                chk.DotColor = currentColor;

                chk.Tag = key;

                // D. 绑定勾选/取消事件
                chk.CheckedChanged += CurveToggle_CheckedChanged;

                // E. 把 CheckBox 加到右侧面板
                flowLayoutCurves.Controls.Add(chk);
            }

            ResizeCurveToggles();

            // 4. 启动定时器，每 100ms 刷新一次图表（定时器已在构造函数中初始化并绑定）
            _uiTimer.Start();

            // 5. 启动底层采集引擎。传入全部设备（含初始禁用），之后勾选启用才有 Runner 可恢复。
            foreach (var dev in _deviceList) dev.Status = dev.Enabled ? "未连接" : "已停用";
            AppendLog($"开始采集：启用设备 {devices.Count} 台（{string.Join("、", devices.Select(d => d.Name))}）");
            // 先确定会话号再启动任务，避免本地极速连接时首批事件因 UI 尚未赋值被丢弃
            _sessionId = Guid.NewGuid().ToString("N");
            _isCollecting = true;
            try
            {
                await _engine.StartAsync(_deviceList.ToList(), _sessionId);
            }
            catch
            {
                _isCollecting = false;
                _sessionId = "";
                _uiTimer.Stop();
                throw;
            }

            // 所有可能失败的初始化均已完成，此时才清空上一轮历史，避免启动失败导致数据丢失
            _historyData.Clear();
            btnStart.Text = "停止采集";
            lblStatus.Text = ComputeCollectStatus();
            }
            catch (Exception ex)
            {
                _isCollecting = false;
                _sessionId = "";
                _uiTimer?.Stop();
                try { await _engine.StopAsync(); } catch { }
                btnStart.Text = "开始采集";
                lblStatus.Text = "启动失败";
                AppendLog("启动失败：" + ex.Message);
                MessageBox.Show("启动采集失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isStarting = false;
                btnStart.Enabled = true;
                if (!_isCollecting) btnStart.Text = "开始采集";
            }
        }

        private void CurveToggle_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is not CheckBox cb || cb.Tag is not string key) return;
            if (_scatterMap.TryGetValue(key, out var scatter)) scatter.IsVisible = cb.Checked;
            formsPlot.Refresh();
        }

        private void DisposeCurveToggles()
        {
            // 先快照再释放：Dispose 会把自身从父集合移除，直接 foreach 会跳过后续控件
            foreach (Control c in flowLayoutCurves.Controls.Cast<Control>().ToArray())
            {
                if (c is CurveToggle chk) chk.CheckedChanged -= CurveToggle_CheckedChanged;
                c.Dispose();
            }
            flowLayoutCurves.Controls.Clear();
        }
        /// <summary>
        /// 报表工具栏布局：刷新/导出固定，路径框占满中段，浏览与自动导出固定在右侧。
        /// 宽度不足时隐藏路径框（仍可手动输入/浏览），保证复选框不被挤出卡片。
        /// </summary>
        private void LayoutReportToolbar()
        {
            if (panel3 == null || chkAutoExport == null || inputHostPath == null || btnBrowsePath == null) return;
            int width = panel3.ClientSize.Width;
            if (width <= 0) return;
            const int pad = 16;
            const int gap = 12;
            int right = width - pad;
            btnBrowsePath.Visible = true;
            inputHostPath.Visible = true;

            chkAutoExport.AutoSize = false;
            chkAutoExport.Width = TextRenderer.MeasureText(chkAutoExport.Text, chkAutoExport.Font).Width + 44;
            chkAutoExport.Height = Math.Max(26, chkAutoExport.Font.Height + 10);
            chkAutoExport.Location = new Point(Math.Max(pad, right - chkAutoExport.Width), 20);
            right = chkAutoExport.Left - gap;

            btnBrowsePath.Location = new Point(Math.Max(pad, right - btnBrowsePath.Width), 17);
            right = btnBrowsePath.Left - gap;

            int pathLeft = inputHostPath.Left;
            int pathWidth = right - pathLeft;
            // 空间不足时优先隐藏路径框，再隐藏“浏览”；自动导出复选框始终完整可见
            inputHostPath.Visible = pathWidth >= 140;
            if (inputHostPath.Visible)
            {
                inputHostPath.Width = pathWidth;
            }
            else
            {
                btnBrowsePath.Visible = right - pathLeft >= btnBrowsePath.Width;
                if (!btnBrowsePath.Visible)
                {
                    // 把浏览按钮的位置让给复选项，避免二者重叠
                    chkAutoExport.Left = Math.Max(pad, width - pad - chkAutoExport.Width);
                }
            }
        }

        /// <summary>曲线开关宽度跟随右侧面板宽度。</summary>
        private void ResizeCurveToggles()
        {
            int width = flowLayoutCurves.ClientSize.Width - 10;
            if (width < 80) return;
            foreach (Control c in flowLayoutCurves.Controls)
            {
                if (c is CurveToggle) c.Width = width;
            }
        }

        /// <summary>后台状态事件只入队，由 UI 定时器批量消费；过期会话直接丢弃。</summary>
        private void Engine_OnStatus(DeviceStatusEventArgs e)
        {
            if (e.SessionId != _sessionId || this.IsDisposed) return;
            _pendingStatus.Enqueue(e);
        }

        private void ProcessPendingStatus()
        {
            int n = 0;
            while (_pendingStatus.TryDequeue(out var e) && n++ < 2000)
            {
                if (e.SessionId != _sessionId) continue;
                var dev = _deviceList.FirstOrDefault(d => d.Id == e.DeviceId);
                if (dev != null) dev.Status = e.Status;
                AppendLog($"{e.DeviceName}：{e.Status}");
            }
        }

        /// <summary>在运行日志面板追加一行（自动滚动、超长截断）。</summary>
        private void AppendLog(string text)
        {
            if (txtLog.IsDisposed) return;
            if (txtLog.TextLength > 30000)
            {
                txtLog.Text = txtLog.Text.Substring(txtLog.TextLength - 15000);
            }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
        }

        private void btnLogClear_Click(object? sender, EventArgs e)
        {
            txtLog.Clear();
        }

        private void Engine_OnSample(SampleEventArgs e)
        {
            // 会话号在后台线程先校验，停止/重启后的旧事件不会进入 UI 队列
            if (e.SessionId != _sessionId || this.IsDisposed) return;
            _pendingSamples.Enqueue(e);
            // 兜底背压：UI 长时间阻塞时丢弃最旧样本，防止消息队列无限增长（历史上限管不到队列）
            while (_pendingSamples.Count > 50000 && _pendingSamples.TryDequeue(out _))
                Interlocked.Increment(ref _droppedSamples);
        }

        /// <summary>UI 线程每 100ms 批量消费样本，避免高频逐点 BeginInvoke 积压。</summary>
        private void ProcessPendingSamples()
        {
            int processed = 0;
            // 必须先判断额度再出队，否则第 5001 条会被取出后永久丢弃
            while (processed < 5000 && _pendingSamples.TryDequeue(out var e))
            {
                processed++;
                if (e.SessionId != _sessionId) continue;

                // tag 为 null：设备连接失败，把该设备所有实时行标红（按设备 ID，不用名称前缀）
                if (e.Tag == null)
                {
                    foreach (var row in _rtRows)
                    {
                        if (row.DeviceId == e.DeviceId)
                        {
                            row.Status = "设备连接失败";
                            row.IsError = true;
                        }
                    }
                    continue;
                }

                var rtRow = _rtRows.FirstOrDefault(r => r.DeviceId == e.DeviceId && r.TagId == e.TagId);
                if (rtRow == null) continue;

                int decimals = Math.Clamp(e.Tag.Decimals, 0, 15);
                if (e.Value != null)
                {
                    double shown = Math.Round(e.Value.Value, decimals);
                    rtRow.Value = shown;
                    rtRow.UpdateTime = e.Timestamp.ToString("HH:mm:ss.fff");
                    rtRow.Status = "正常";
                    rtRow.IsError = false;

                    _historyData.Add(new HistoryRecord
                    {
                        Timestamp = e.Timestamp,
                        DeviceId = e.DeviceId,
                        TagId = e.TagId,
                        DeviceName = e.DeviceName,
                        TagName = e.Tag.Name,
                        Unit = e.Tag.Unit ?? "",
                        Decimals = decimals,
                        Value = e.Value,
                        IsError = false
                    });

                    string key = e.TagId;
                    if (_plotYData.TryGetValue(key, out var yList) && _plotXData.TryGetValue(key, out var xList))
                    {
                        yList.Add(shown);
                        xList.Add(e.Timestamp.ToOADate());
                        if (yList.Count > MAX_POINTS)
                        {
                            int remove = Math.Max(1, yList.Count - MAX_POINTS);
                            yList.RemoveRange(0, remove);
                            xList.RemoveRange(0, remove);
                        }
                    }
                }
                else
                {
                    rtRow.UpdateTime = e.Timestamp.ToString("HH:mm:ss.fff");
                    rtRow.Status = "读取失败";
                    rtRow.IsError = true;
                    _historyData.Add(new HistoryRecord
                    {
                        Timestamp = e.Timestamp,
                        DeviceId = e.DeviceId,
                        TagId = e.TagId,
                        DeviceName = e.DeviceName,
                        TagName = e.Tag.Name,
                        Unit = e.Tag.Unit ?? "",
                        Decimals = decimals,
                        Value = null,
                        IsError = true
                    });
                }
            }

            // 批量淘汰历史，避免每条记录都搬运整个 List
            if (_historyData.Count > MAX_POINTS + HISTORY_TRIM_BATCH)
                _historyData.RemoveRange(0, _historyData.Count - MAX_POINTS);

            // 背压丢弃在 UI 线程汇报后清零，防止队列溢出被静默吞掉
            long dropped = Interlocked.Exchange(ref _droppedSamples, 0);
            if (dropped > 0) AppendLog($"界面繁忙，丢弃了 {dropped} 条最旧样本");
        }

        private void dgvRealtime_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRealtime.Rows[e.RowIndex].DataBoundItem is RealtimeRow row)
            {
                if (row.IsError)
                {
                    e.CellStyle.ForeColor = Theme.Danger;
                }
                else
                {
                    e.CellStyle.ForeColor = Theme.Text;
                }
            }
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            // 先消费后台批次，再刷新状态与图表
            ProcessPendingStatus();
            ProcessPendingSamples();

            // 顶部状态实时反映真实连接情况（设备全离线时不能还显示“采集中”）；有临时提示时让提示优先
            if (_statusHintTimer is not { Enabled: true })
            {
                lblStatus.Text = ComputeCollectStatus();
            }

            if (formsPlot == null || _plotYData.Count == 0) return;

            // 获取第一组数据（任意一组即可），看看现在有多少个点
            var anyList = _plotXData.Values.FirstOrDefault();
            if (anyList != null && anyList.Count > 0)
            {
                // 假设我们只显示屏幕 X 轴上的最近 600 个点（代表最近一段时间，而不是只存600个点）
                int displayPoints = 600;
                if (anyList.Count > displayPoints)
                {
                    // 计算 X 轴的最大值和最小值，让它只显示最后 600 个点的时间范围
                    double minX = anyList[anyList.Count - displayPoints];
                    double maxX = anyList[anyList.Count - 1];

                    // 设置视图范围，让曲线随着时间自动向左滚动
                    formsPlot.Plot.Axes.SetLimitsX(minX, maxX);
                }
                else
                {
                    // 如果数据还没满 600 个，就动态自适应
                    formsPlot.Plot.Axes.AutoScaleX();
                }

                // Y 轴跟随当前数据自适应，避免量程不匹配时曲线跑到画面外
                formsPlot.Plot.Axes.AutoScaleY();
            }

            formsPlot.Refresh();
        }
        private void FormsPlot_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_scatterMap.Count == 0)
            {
                if (_crosshair != null) _crosshair.IsVisible = false;
                _toolTip.Hide(formsPlot);
                formsPlot.Refresh();
                return;
            }

            // 1. 获取鼠标当前的 X 坐标（时间）
            var mouseCoordinates = formsPlot.Plot.GetCoordinates(e.X, e.Y);
            double mouseX = mouseCoordinates.X;

            // 2. 显示十字光标，X 轴跟随鼠标移动
            if (_crosshair == null) return;
            _crosshair.IsVisible = true;
            _crosshair.X = mouseX;

            // 3. 查找最近的数据点
            string tooltipText = "";

            // 遍历所有可见的曲线
            foreach (var kvp in _scatterMap)
            {
                var scatter = kvp.Value;
                if (!scatter.IsVisible) continue; // 跳过没勾选的曲线

                if (_plotXData.ContainsKey(kvp.Key))
                {
                    var xList = _plotXData[kvp.Key];
                    var yList = _plotYData[kvp.Key];

                    if (xList.Count == 0) continue;

                    // 使用二分查找或者简单的遍历，找到离 mouseX 最近的点
                    // 这里为了简单，假设数据是按时间顺序排列的，我们找最后一个小于等于 mouseX 的点
                    int index = xList.FindLastIndex(x => x <= mouseX);
                    if (index >= 0)
                    {
                        double pointX = xList[index];
                        double pointY = yList[index];

                        // 把时间转回 DateTime 格式显示
                        DateTime dt = DateTime.FromOADate(pointX);

                        // 拼接提示文字
                        // 用点位 ID 找回显示名，避免浮层显示无意义的 GUID
                    var rt = _rtRows.FirstOrDefault(r => r.TagId == kvp.Key);
                    string label = rt?.TagFullName ?? kvp.Key;
                    int dec = 2;
                    var hist = _historyData.LastOrDefault(h => h.TagId == kvp.Key);
                    if (hist != null) dec = Math.Clamp(hist.Decimals, 0, 15);
                    tooltipText += $"{label}: {Math.Round(pointY, dec)}  ({dt:HH:mm:ss})\n";
                    }
                }
            }

            // 4. 显示 ToolTip
            if (!string.IsNullOrEmpty(tooltipText))
            {
                // 在鼠标旁边显示
                _toolTip.Show(tooltipText, formsPlot, e.X + 15, e.Y + 15, 3000);
            }
            else
            {
                _toolTip.Hide(formsPlot);
            }

            formsPlot.Refresh();
        }

        /// <summary>停止采集：并发调用（按钮/关窗）复用同一个停止任务，避免重复排空与导出。</summary>
        private Task StopCollectionAsync(bool runAutoExport)
        {
            if (_stopTask is { IsCompleted: false }) return _stopTask;
            var task = StopCollectionCoreAsync(runAutoExport);
            _stopTask = task;
            return task;
        }

        private async Task StopCollectionCoreAsync(bool runAutoExport)
        {
            _isStopping = true;
            btnStart.Enabled = false;
            btnStart.Text = "停止中…";
            try
            {
                _uiTimer?.Stop();
                await _engine.StopAsync();

                // 引擎已退出，排空队列中本会话剩余样本，再允许报表读取历史
                ProcessPendingStatus();
                while (!_pendingSamples.IsEmpty) ProcessPendingSamples();
                _sessionId = "";

                _isCollecting = false;
                btnStart.Text = "开始采集";
                lblStatus.Text = "待机 (已停止)";
                foreach (var dev in _deviceList) dev.Status = dev.Enabled ? "未连接" : "已停用";
                AppendLog("采集已停止");

                if (runAutoExport && chkAutoExport.Checked && _historyData.Count > 0)
                {
                    try
                    {
                        BuildReportTables();
                        string dir = txtExportPath.Text;
                        if (string.IsNullOrWhiteSpace(dir)) dir = Application.StartupPath;
                        Directory.CreateDirectory(dir);
                        string fileName = $"AutoReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                        string fullPath = Path.Combine(dir, fileName);
                        if (ExportDataToExcel(fullPath))
                            lblStatus.Text = $"已停止，并自动导出至: {fileName}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("自动导出失败：" + ex.Message);
                    }
                }
            }
            finally
            {
                _isStopping = false;
                btnStart.Enabled = true;
                if (!_isCollecting) btnStart.Text = "开始采集";
            }
        }

        private void formsPlot_MouseLeave(object? sender, EventArgs e)
        {
            if (_crosshair != null) _crosshair.IsVisible = false;
            _toolTip.Hide(formsPlot);
        }

        // 最近一次报表快照：界面与 Excel 共用同一数据集，避免“主表/统计口径不一致”
        private DataTable? _reportTable;
        private DataTable? _statsTable;

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            if (_historyData.Count == 0)
            {
                MessageBox.Show("当前没有采集数据！\n开始采集并产生记录后再刷新。", "暂无数据");
                return;
            }
            BuildReportTables();
        }

        /// <summary>
        /// 由同一份内存历史生成明细与统计：
        /// 明细按原始时间戳逐条保留（不再按秒丢样）；统计与明细使用完全相同的记录集合。
        /// </summary>
        private void BuildReportTables()
        {
            if (_historyData.Count == 0) return;
            var report = ReportBuilder.Build(_historyData);
            _reportTable = report.Detail;
            _statsTable = report.Statistics;

            dgvReport.DataSource = _reportTable;
            dgvReport.ReadOnly = true;
            // Fill 模式下 MinimumWidth 会参与布局，保证关键列不被压成省略号
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SetGridColumnWidths(dgvReport, ("序号", 58, 58), ("采集时间", 218, 230),
                ("设备", 110, 150), ("点位", 110, 150), ("数值", 80, 110),
                ("单位", 58, 70), ("状态", 70, 90));
            if (dgvReport.Columns["采集时间"] is { } timeCol)
                timeCol.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss.fff";

            dgvStatistics.DataSource = _statsTable;
            dgvStatistics.ReadOnly = true;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SetGridColumnWidths(dgvStatistics, ("设备", 110, 150), ("点位", 110, 150),
                ("单位", 58, 70), ("成功次数", 76, 90), ("失败次数", 76, 90),
                ("最小值", 80, 110), ("最大值", 80, 110), ("平均值", 80, 110));

            AppendLog($"报表已刷新：{_historyData.Count} 条记录 / {_statsTable.Rows.Count} 个点位");
        }

        private static void SetGridColumnWidths(DataGridView grid,
            params (string Name, int Minimum, int FillWeight)[] widths)
        {
            foreach (var (name, minimum, weight) in widths)
            {
                if (grid.Columns[name] is not { } col) continue;
                col.MinimumWidth = minimum;
                col.FillWeight = weight;
            }
        }

        private void btndaochu_Click(object sender, EventArgs e)    
        {
            // 始终从原始历史重建快照，避免表格未刷新或被编辑导致导出陈旧/被篡改的数据
            if (_historyData.Count == 0) { MessageBox.Show("没有可导出的数据！"); return; }
            BuildReportTables();

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel 文件|*.xlsx",
                FileName = $"Modbus数据报表_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (ExportDataToExcel(sfd.FileName))
                {
                    MessageBox.Show("导出成功！", "提示");
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{sfd.FileName}\"");
                }
            }
        }

        private void btnBrowsePath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "请选择 Excel 文件保存目录";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtExportPath.Text = fbd.SelectedPath;
                }
            }
        }
        // 公共导出：直接写类型化 DataTable 快照，数值为 numeric、时间为日期时间，不读 UI 单元格字符串
        private bool ExportDataToExcel(string fullPath)
        {
            try
            {
                if (_reportTable == null || _statsTable == null) BuildReportTables();
                if (_reportTable == null || _statsTable == null) return false;

                ReportBuilder.SaveExcel(new ReportData(_reportTable, _statsTable), fullPath);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("导出失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }

}