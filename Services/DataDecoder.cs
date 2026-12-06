using ModbusAcquisitionSystem.Models;

namespace ModbusAcquisitionSystem.Services
{
    public static class DataDecoder
    {
        public static double Decode(ushort[] raw, TagConfig tag)
        {
            double rawValue;

            if (tag.DataType == "Int16")
            {
                rawValue = (short)raw[0];
            }
            else if (tag.DataType == "UInt16")
            {
                rawValue = raw[0];
            }
            else if (tag.DataType == "Float32")
            {
                // 处理字序 (Modbus 寄存器每个 16 位)
                byte[] bytes = new byte[4];
                byte[] highWord = BitConverter.GetBytes(raw[0]);
                byte[] lowWord = BitConverter.GetBytes(raw[1]);

                // 根据 ABCD / CDAB 组合字节
                if (tag.WordOrder == "ABCD") { bytes[0] = highWord[1]; bytes[1] = highWord[0]; bytes[2] = lowWord[1]; bytes[3] = lowWord[0]; }
                else if (tag.WordOrder == "CDAB") { bytes[0] = lowWord[1]; bytes[1] = lowWord[0]; bytes[2] = highWord[1]; bytes[3] = highWord[0]; }
                else throw new ArgumentException($"未知字序: {tag.WordOrder}，仅支持 ABCD / CDAB");

                // 如果系统是小端，可能需要 Array.Reverse(bytes);
                if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
                rawValue = BitConverter.ToSingle(bytes, 0);
            }
            else
            {
                throw new ArgumentException($"未知数据类型: {tag.DataType}");
            }

            // 工程量换算：原始值 * 系数 + 偏移
            return (rawValue * tag.Scale) + tag.Offset;
        }

        public static int GetRegisterCount(string dataType) => (dataType == "Float32") ? 2 : 1;
    }
}
