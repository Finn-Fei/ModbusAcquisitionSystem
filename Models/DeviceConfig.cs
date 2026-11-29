namespace ModbusAcquisitionSystem.Models
{
    public class DeviceConfig
    {
        public string Name { get; set; } = "新设备";
        public string ConnectionType { get; set; } = "RTU"; // 或 "TCP"

        // RTU 参数
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;

        // TCP 参数
        public string IpAddress { get; set; } = "127.0.0.1";
        public int TcpPort { get; set; } = 502;

        public byte SlaveId { get; set; } = 1;
        public int ScanIntervalMs { get; set; } = 1000;
        public List<TagConfig> Tags { get; set; } = new();
    }

}

