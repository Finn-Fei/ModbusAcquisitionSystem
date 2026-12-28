using System.Text.Json.Serialization;

namespace ModbusAcquisitionSystem.Models
{
    public class TagConfig
    {
        // 稳定标识：同设备内点位重名也不会串实时行/曲线/历史
        [System.ComponentModel.Browsable(false)]
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "新点位";      // 点位名称
        public ushort Address { get; set; } = 0;          // 地址
        public string FunctionCode { get; set; } = "03";  // 功能码 (03/04)
        public string DataType { get; set; } = "Float32"; // 数据类型
        public string WordOrder { get; set; } = "CDAB";   // 字序
        public double Scale { get; set; } = 1.0;          // 系数
        public double Offset { get; set; } = 0.0;         // 偏移
        public string Unit { get; set; } = "";            // 单位
        public int Decimals { get; set; } = 2;            // 小数位
        public bool Enabled { get; set; } = true;         // 是否启用
          [JsonIgnore]                                 // 新增：专门给 UI 用的“所属设备”标识，不保存到 JSON 中
        public string BindDeviceName { get; set; } = "";
    }
}
