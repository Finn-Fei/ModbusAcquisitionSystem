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

            // 2. 绑定底层采集回调事件
            _engine.OnDataReceived += Engine_OnDataReceived;

            // 3. 初始化 UI 刷新定时器
            _uiTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _uiTimer.Tick += UiTimer_Tick;
            // 添加十字光标
            CreateCrosshair(); // 十字光标
            // 绑定鼠标移动事件
            formsPlot.MouseMove += FormsPlot_MouseMove;

            // 曲线勾选列表随面板宽度自适应
            flowLayoutCurves.Resize += (s, e) => ResizeCurveToggles();

            // 设备改名后同步点位归属、刷新状态下拉选项
            dgvDevices.CellValueChanged += dgvDevices_CellValueChanged;
            dgvDevices.RowsRemoved += dgvDevices_RowsRemoved;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 关闭前停止采集并解除订阅，避免后台线程继续向已销毁的窗体发数据
            _uiTimer?.Stop();
            if (_engine != null)
            {
                _engine.OnDataReceived -= Engine_OnDataReceived;
                _engine.Stop();
            }
            base.OnFormClosing(e);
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

        private BindingList<TagConfig> _allTags;
        private BindingList<DeviceConfig> _deviceList;
        private BindingList<RealtimeRow> _rtRows = new BindingList<RealtimeRow>();
        private System.Windows.Forms.Timer _uiTimer;
        // 用于 ScottPlot 的数据缓存池（字典：点位名 -> 数据数组）
        private Dictionary<string, List<double>> _plotYData = new Dictionary<string, List<double>>();
        // 字典：点位全名 -> X轴数据列表（时间，存为 OADate 格式方便绘图）
        private Dictionary<string, List<double>> _plotXData = new Dictionary<string, List<double>>();

        private const int MAX_POINTS = 36000; // 最多保留 36000 个点（约 600 分钟数据，视采集频率而定）

        private PollingEngine _engine;
        // 字典：点位全名 -> ScottPlot 的曲线对象
        private Dictionary<string, ScottPlot.Plottables.Scatter> _scatterMap = new Dictionary<string, ScottPlot.Plottables.Scatter>();
        private ScottPlot.Plottables.Crosshair _crosshair;
        private ToolTip _toolTip = new ToolTip(); // WinForms 自带的提示框
        private List<HistoryRecord> _historyData = new List<HistoryRecord>();
        private DateTime _collectionStartTime;

        // 配置绑定/联动同步期间置真，屏蔽表格联动事件，防止死循环与误触发
        private bool _isBindingConfig;
        // 设备名编辑前的旧值，用于改名后同步点位归属
        private string? _editingDeviceOldName;

        // 顶部状态胶囊的临时提示（几秒后自动回到“待机”）
        private System.Windows.Forms.Timer _statusHintTimer;
        private string _statusHintText;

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

            // 尝试加载配置
            var devices = ConfigManager.LoadConfig();
            // 默认显示设备配置页面，并高亮对应按钮
            SwitchPanel(panelDevice, btnNavDevice);

            bool isFirstRun = devices.Count == 0;
            if (isFirstRun)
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
                : $"配置已加载 · {devices.Count} 个设备");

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

        private void StatusHintTimer_Tick(object sender, EventArgs e)
        {
            _statusHintTimer.Stop();
            // 如果期间状态已被“采集中/已停止”等覆盖，就不要把提示盖回去
            if (lblStatus.Text == _statusHintText)
            {
                lblStatus.Text = "待机";
            }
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
        //新增设备
        private void btnnewadd_Click(object sender, EventArgs e)
        {
            // 关键：结束当前的单元格编辑，防止数据冲突
            dgvDevices.EndEdit();

            _deviceList.Add(new DeviceConfig
            {
                Name = "新设备",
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
        }

        //删除设备
        private void btndelete_Click(object sender, EventArgs e)
        {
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
            // 结束表格当前编辑，防止漏掉最后修改的数据
            dgvDevices.EndEdit();

            // 将 BindingList 转换为 List 并保存
            try
            {
                ConfigManager.SaveConfig(_deviceList.ToList());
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

                if (device.ConnectionType == "RTU" && (propName == "IpAddress" || propName == "TcpPort"))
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
            // 判断当前准备编辑的列是不是“串口名称”列
            string propName = dgvDevices.Columns[e.ColumnIndex].DataPropertyName;
            if (propName == "PortName")
            {
                var colPort = dgvDevices.Columns[e.ColumnIndex] as DataGridViewComboBoxColumn;
                if (colPort != null)
                {
                    // 保存当前选中的值
                    string currentVal = dgvDevices.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();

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
            else if (colName == "colConnType")
            {
                // RTU/TCP 切换后，重新绘制无效字段的灰度
                dgvDevices.Invalidate();
            }
        }

        private void dgvDevices_RowsRemoved(object? sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (_isBindingConfig) return;
            RefreshTagDeviceOptions();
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



        private void btnnewaddtag_Click(object sender, EventArgs e)
        {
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
            dgvTags.EndEdit();

            // 1. 先把所有设备的旧点位清空，准备重新分配
            //    与轮询线程的 lock(device) 快照互斥，避免采集运行中枚举触发 InvalidOperationException
            foreach (var device in _deviceList)
            {
                lock (device) device.Tags.Clear();
            }

            // 2. 遍历全局点位列表，根据下拉框的归属，塞回对应设备
            var orphans = new List<TagConfig>();
            foreach (var tag in _allTags)
            {
                var targetDevice = _deviceList.FirstOrDefault(d => d.Name == tag.BindDeviceName);
                if (targetDevice != null)
                {
                    lock (targetDevice) targetDevice.Tags.Add(tag);
                }
                else
                {
                    orphans.Add(tag);
                }
            }

            // 3. 保存整个设备树（现在点位已经挂载回正确的设备上了）
            try
            {
                ConfigManager.SaveConfig(_deviceList.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (orphans.Count > 0)
            {
                string names = string.Join("、", orphans.Take(5).Select(t => t.Name));
                string more = orphans.Count > 5 ? " 等" : "";
                MessageBox.Show(
                    $"已保存，但有 {orphans.Count} 个点位找不到所属设备，未写入配置：\n{names}{more}\n请重新指定这些点位的「所属设备」后再保存。",
                    "部分点位未保存", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("点位配置已保存！", "成功");
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // 1. 先做前置校验，避免校验失败时残留定时器等半初始化状态
            var devices = _deviceList.ToList();
            if (!devices.Any()) { MessageBox.Show("请先添加设备！"); return; }

            //清空历史数据
            _historyData.Clear();
            _collectionStartTime = DateTime.Now;

            // 2. 清空并初始化实时表格的数据源
            _rtRows.Clear();
            foreach (var dev in devices)
            {
                if (dev.Tags == null || dev.Tags.Count == 0)
                    continue;
                // 只采集“启用”的点位，与轮询引擎的过滤保持一致
                foreach (var tag in dev.Tags.Where(t => t.Enabled))
                {
                    _rtRows.Add(new RealtimeRow
                    {
                        TagFullName = $"{dev.Name} - {tag.Name}",
                        Value = 0,
                        Unit = tag.Unit,
                        UpdateTime = "--",
                        Status = "等待采集...",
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
            flowLayoutCurves.Controls.Clear();

            // 设置 X 轴底部显示为时间格式（ScottPlot 5 语法）
            formsPlot.Plot.Axes.DateTimeTicksBottom();
            Theme.StylePlot(formsPlot);

            int colorIndex = 0;
            // 统一使用主题曲线配色
            var winColors = Theme.ChartPalette;

            foreach (var row in _rtRows)
            {
                // 创建空列表
                _plotYData[row.TagFullName] = new List<double>();
                _plotXData[row.TagFullName] = new List<double>();

                // 添加空的 Scatter，稍后动态喂数据
                var scatter = formsPlot.Plot.Add.Scatter(_plotXData[row.TagFullName], _plotYData[row.TagFullName]);
                scatter.LegendText = row.TagFullName;

                // 颜色设置（用你之前的代码）
                var currentColor = winColors[colorIndex % winColors.Length];
                scatter.Color = ScottPlot.Color.FromColor(currentColor);
                scatter.LineWidth = 2;
                scatter.MarkerSize = 0; // 纯曲线更清爽
                colorIndex++;

                _scatterMap[row.TagFullName] = scatter;

                // C. 动态生成右侧的曲线开关（色点 + 名称）
                CurveToggle chk = new CurveToggle();
                chk.Text = row.TagFullName;
                chk.Width = Math.Max(80, flowLayoutCurves.ClientSize.Width - 4);
                chk.Checked = true;

                chk.DotColor = currentColor;

                chk.Tag = row.TagFullName;

                // D. 绑定勾选/取消事件
                chk.CheckedChanged += (s, ev) =>
                {
                    var checkbox = s as CheckBox;
                    string tagName = checkbox.Tag.ToString();

                    if (_scatterMap.ContainsKey(tagName))
                    {
                        _scatterMap[tagName].IsVisible = checkbox.Checked;
                    }

                    formsPlot.Refresh();
                };

                // E. 把 CheckBox 加到右侧面板
                flowLayoutCurves.Controls.Add(chk);
            }

            ResizeCurveToggles();

            // 4. 启动定时器，每 100ms 刷新一次图表（定时器已在构造函数中初始化并绑定）
            _uiTimer.Start();

            // 5. 启动底层采集引擎（事件已在构造函数中订阅，这里只启动，不得重复订阅）
            _engine.Start(devices);

            lblStatus.Text = "采集中...";
            btnStart.Enabled = false;
            btnStop.Enabled = true;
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

        private void Engine_OnDataReceived(string deviceName, TagConfig tag, double? value)
        {
            if (this.IsDisposed) return;

            // 窗体句柄可能在校验后被销毁，BeginInvoke 会抛异常，这里兜底吞掉
            try
            {
                this.BeginInvoke(new Action(() =>
                {
                // 清空历史数据报表，如果 tag 是 null，说明是设备连接失败，直接跳过历史记录
                if (tag != null)
                {
                    _historyData.Add(new HistoryRecord
                    {
                        Timestamp = DateTime.Now,
                        DeviceName = deviceName,
                        TagName = tag.Name, // 这样就不会报错了
                        Value = value,
                        IsError = (value == null)
                    });

                    // 历史数据同样受 MAX_POINTS 约束：超出上限丢弃最老的记录，防止长期运行内存膨胀
                    if (_historyData.Count > MAX_POINTS)
                    {
                        _historyData.RemoveRange(0, _historyData.Count - MAX_POINTS);
                    }
                }

                // 【关键修复】：如果 tag 是 null，说明是设备连接失败（比如串口打不开）
                if (tag == null)
                {
                    // 遍历表格，把这个设备下的所有点位都标记为异常
                    foreach (var row in _rtRows)
                    {
                        if (row.TagFullName.StartsWith($"{deviceName} - "))
                        {
                            row.Status = "设备连接失败";
                            row.IsError = true;
                        }
                    }
                    return; // 直接结束，不要去读 tag.Name
                }

                // 下面的代码是正常的单点位数据更新逻辑
                string fullName = $"{deviceName} - {tag.Name}";
                var targetRow = _rtRows.FirstOrDefault(r => r.TagFullName == fullName);

                if (targetRow != null && value != null)
                {
                    targetRow.Value = Math.Round(value.Value, tag.Decimals);
                    targetRow.UpdateTime = DateTime.Now.ToString("HH:mm:ss.fff");
                    targetRow.Status = "正常";
                    targetRow.IsError = false;

                    // 【关键修复】：更新图表数据
                    if (_plotYData.ContainsKey(fullName) && _plotXData.ContainsKey(fullName))
                    {
                        var yList = _plotYData[fullName];
                        var xList = _plotXData[fullName];

                        // 1. 添加最新数据（X轴存时间的 OADate 格式，ScottPlot 能识别）
                        yList.Add(targetRow.Value);
                        xList.Add(DateTime.Now.ToOADate());

                        // 2. 如果超出最大点数，移除最老的数据，实现滚动效果
                        if (yList.Count > MAX_POINTS)
                        {
                            yList.RemoveAt(0);
                            xList.RemoveAt(0);
                        }

                        // 3. 通知图表刷新（更新绑定的 List 数据）
                        // ScottPlot 5 中，直接更新数据源列表后，可能不需要重新赋值，只需 Refresh
                    }
                }
                else if (targetRow != null)
                {
                    // 单点位读取失败：行状态如实标记为异常，不能只把记录记到历史里
                    targetRow.UpdateTime = "--";
                    targetRow.Status = "读取失败";
                    targetRow.IsError = true;
                }
                }));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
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

        private void UiTimer_Tick(object sender, EventArgs e)
        {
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
        private void FormsPlot_MouseMove(object sender, MouseEventArgs e)
        {
            if (_scatterMap.Count == 0)
            {
                _crosshair.IsVisible = false;
                _toolTip.Hide(formsPlot);
                formsPlot.Refresh();
                return;
            }

            // 1. 获取鼠标当前的 X 坐标（时间）
            var mouseCoordinates = formsPlot.Plot.GetCoordinates(e.X, e.Y);
            double mouseX = mouseCoordinates.X;

            // 2. 显示十字光标，X 轴跟随鼠标移动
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
                        tooltipText += $"{kvp.Key}: {Math.Round(pointY, 2)}  ({dt:HH:mm:ss})\n";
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

        private void btnStop_Click(object sender, EventArgs e)
        {
            // 1. 先停止采集
            _engine?.Stop();
            _uiTimer?.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            lblStatus.Text = "待机 (已停止)";

            // 2. 判断是否勾选了自动导出
            if (chkAutoExport.Checked && _historyData.Count > 0)
            {
                try
                {
                    // 2.1 确保导出前，先刷新一次数据表格，否则 dgvReport 里是空的
                    // 这里可以直接调用你之前写的刷新逻辑方法
                    btnrefresh_Click(null, null);

                    // 2.2 检查目录是否存在，不存在则创建
                    string dir = txtExportPath.Text;
                    if (string.IsNullOrWhiteSpace(dir)) dir = Application.StartupPath; // 兜底
                    if (!Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }

                    // 2.3 拼接文件名
                    string fileName = $"AutoReport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                    string fullPath = Path.Combine(dir, fileName);

                    // 2.4 调用公共导出方法
                    if (ExportDataToExcel(fullPath))
                    {
                        // 可选：弹窗提醒导出成功，或者静默处理在状态栏提示
                        // MessageBox.Show($"已自动生成 Excel: {fileName}", "成功");

                        // 你截图中有一个“打开目录”按钮，这里可以顺便在底部 Label 提个醒
                        lblStatus.Text = $"已停止，并自动导出至: {fileName}";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("自动导出失败：" + ex.Message);
                }
            }
        }

        private void formsPlot_MouseLeave(object sender, EventArgs e)
        {
            _crosshair.IsVisible = false;
            _toolTip.Hide(formsPlot);
        }

        private void btnrefresh_Click(object sender, EventArgs e)
        {
            if (_historyData.Count == 0)
            {
                MessageBox.Show("当前没有采集数据！");
                return;
            }

            // 1. 提取所有不重复的时间点（按秒截断合并，作为行）
            // 为了防止同一毫秒的数据分散，按 "yyyy-MM-dd HH:mm:ss" 分组
            var timeGroups = _historyData
                .GroupBy(x => x.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"))
                .OrderBy(x => x.Key)
                .TakeLast(5000) // 只取最新 5000 条时间点
                .ToList();

            // 2. 提取所有不重复的点位名称（作为列名）
            var tagNames = _historyData.Select(x => $"{x.DeviceName}·{x.TagName}").Distinct().ToList();

            // 3. 构建 DataTable 用于绑定
            DataTable dt = new DataTable();
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("采集时间", typeof(string));
            foreach (var tag in tagNames)
            {
                dt.Columns.Add(tag, typeof(double)); // 每个点位一列
            }

            // 4. 填充数据
            int index = 1;
            foreach (var group in timeGroups)
            {
                DataRow row = dt.NewRow();
                row["序号"] = index++;
                row["采集时间"] = group.Key;

                // 在这个时间组里找对应点位的数据
                foreach (var tag in tagNames)
                {
                    // 找该时间点、该点位的数据
                    var record = group.FirstOrDefault(x => $"{x.DeviceName}·{x.TagName}" == tag);
                    if (record != null && record.Value.HasValue)
                    {
                        row[tag] = Math.Round(record.Value.Value, 2);
                    }
                }
                dt.Rows.Add(row);
            }

            // 5. 绑定到 UI 表格
            dgvReport.DataSource = dt;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // 自动填满

            // 5.1 序号/时间列给固定权重，避免点位列一多就被挤成省略号
            if (dgvReport.Columns.Contains("序号")) dgvReport.Columns["序号"].MinimumWidth = 58;
            if (dgvReport.Columns.Contains("采集时间")) dgvReport.Columns["采集时间"].MinimumWidth = 172;

            // 6. 刷新统计表
            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            DataTable dtStat = new DataTable();
            dtStat.Columns.Add("设备");
            dtStat.Columns.Add("点位");
            dtStat.Columns.Add("单位");
            dtStat.Columns.Add("采集次数", typeof(int));
            dtStat.Columns.Add("失败次数", typeof(int));
            dtStat.Columns.Add("最小值", typeof(double));
            dtStat.Columns.Add("最大值", typeof(double));
            dtStat.Columns.Add("平均值", typeof(double));

            // 按设备+点位进行分组统计
            var stats = _historyData.GroupBy(x => new { x.DeviceName, x.TagName });

            foreach (var group in stats)
            {
                var successData = group.Where(x => !x.IsError && x.Value.HasValue).Select(x => x.Value.Value).ToList();

                DataRow row = dtStat.NewRow();
                row["设备"] = group.Key.DeviceName;
                row["点位"] = group.Key.TagName;
                row["采集次数"] = successData.Count;
                row["失败次数"] = group.Count(x => x.IsError);

                if (successData.Count > 0)
                {
                    row["最小值"] = Math.Round(successData.Min(), 2);
                    row["最大值"] = Math.Round(successData.Max(), 2);
                    row["平均值"] = Math.Round(successData.Average(), 2);
                }
                else
                {
                    // double 列不能写字符串 "..."，写 DBNull（表格显示为空），否则会抛异常
                    row["最小值"] = DBNull.Value;
                    row["最大值"] = DBNull.Value;
                    row["平均值"] = DBNull.Value;
                }
                dtStat.Rows.Add(row);
            }

            dgvStatistics.DataSource = dtStat;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btndaochu_Click(object sender, EventArgs e)    
        {
            if (dgvReport.Rows.Count == 0) { MessageBox.Show("没有可导出的数据，请先刷新报表！"); return; }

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
        //抽离公共导出方法 返回 bool 表示是否导出成功，方便后续判断
        private bool ExportDataToExcel(string fullPath)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    // 1. 导出主报表数据到 Sheet1
                    var ws1 = workbook.Worksheets.Add("采集数据");
                    for (int c = 1; c <= dgvReport.Columns.Count; c++)
                    {
                        ws1.Cell(1, c).Value = dgvReport.Columns[c - 1].HeaderText;
                        ws1.Cell(1, c).Style.Font.Bold = true;
                    }
                    for (int r = 0; r < dgvReport.Rows.Count; r++)
                    {
                        for (int c = 0; c < dgvReport.Columns.Count; c++)
                        {
                            ws1.Cell(r + 2, c + 1).Value = dgvReport.Rows[r].Cells[c].Value?.ToString() ?? "";
                        }
                    }
                    ws1.Columns().AdjustToContents();

                    // 2. 导出统计表到 Sheet2
                    var ws2 = workbook.Worksheets.Add("点位统计");
                    for (int c = 1; c <= dgvStatistics.Columns.Count; c++)
                    {
                        ws2.Cell(1, c).Value = dgvStatistics.Columns[c - 1].HeaderText;
                        ws2.Cell(1, c).Style.Font.Bold = true;
                    }
                    for (int r = 0; r < dgvStatistics.Rows.Count; r++)
                    {
                        for (int c = 0; c < dgvStatistics.Columns.Count; c++)
                        {
                            ws2.Cell(r + 2, c + 1).Value = dgvStatistics.Rows[r].Cells[c].Value?.ToString() ?? "";
                        }
                    }
                    ws2.Columns().AdjustToContents();

                    // 保存文件
                    workbook.SaveAs(fullPath);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("导出失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

    }

}