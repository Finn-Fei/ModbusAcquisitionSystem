namespace ModbusAcquisitionSystem.Models
{
    public class HistoryRecord
    {
        public DateTime Timestamp { get; set; }
        public string DeviceId { get; set; } = "";
        public string TagId { get; set; } = "";
        public string DeviceName { get; set; } = "";
        public string TagName { get; set; } = "";
        public string Unit { get; set; } = "";
        public int Decimals { get; set; } = 2;
        public double? Value { get; set; }
        public bool IsError { get; set; }
    }
}
