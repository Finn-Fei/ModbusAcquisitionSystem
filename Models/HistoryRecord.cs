using System;
using System.Collections.Generic;
using System.Text;

namespace ModbusAcquisitionSystem.Models
{
    internal class HistoryRecord
    {
        public DateTime Timestamp { get; set; }
        public string DeviceName { get; set; }
        public string TagName { get; set; }
        public double? Value { get; set; }
        public bool IsError { get; set; }
    }
}
