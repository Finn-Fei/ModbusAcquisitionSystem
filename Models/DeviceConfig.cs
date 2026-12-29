using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace ModbusAcquisitionSystem.Models
{
    public class DeviceConfig : INotifyPropertyChanged
    {
        // 稳定标识：运行时事件、实时行、曲线和历史均用它关联，名称仅用于显示
        [Browsable(false)]
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "新设备";
        // RTU / RS485 / RS422 都是串口（后两者只是电气接口不同，协议同为 Modbus RTU）/ TCP 以太网
        public string ConnectionType { get; set; } = "RTU";
        // 采集开关：未启用的设备不参与采集；后台轮询线程会读取，用 volatile 保证跨线程可见性
        private volatile bool _enabled = true;
        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        // RTU 参数
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        // 保留字段：当前版本不实现软件 RTS 换向；仅自动方向/自带方向控制的转换器可用
        [Browsable(false)]
        public bool RtsDirectionControl { get; set; } = false;

        // TCP 参数
        public string IpAddress { get; set; } = "127.0.0.1";
        public int TcpPort { get; set; } = 502;
        // TCP 模式："客户端"=主动连接设备（IP/端口为设备的）；"服务器"=本机监听，设备连入后采集
        public string TcpMode { get; set; } = "客户端";

        [System.ComponentModel.Browsable(false)] // 计算属性，不进设备表（防 DataGridView 自动生成列）
        public bool IsRtu => ConnectionType is "RTU" or "RS485" or "RS422";
        [System.ComponentModel.Browsable(false)]
        public bool IsTcpServer => ConnectionType == "TCP" && TcpMode == "服务器";

        public byte SlaveId { get; set; } = 1;
        public int ScanIntervalMs { get; set; } = 1000;
        public List<TagConfig> Tags { get; set; } = new();

        // 运行时连接状态，仅用于界面显示，不写入配置
        private string _status = "未连接";
        [JsonIgnore]
        [Browsable(false)]
        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null!)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
