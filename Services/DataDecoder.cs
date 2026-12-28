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
            else if (tag.DataType == "Float32" || tag.DataType == "Int32")
            {
                // 32 位类型占 2 个寄存器，先按字序组合出 4 字节
                byte[] bytes = CombineRegisters(raw, tag);

                // 如果系统是小端，可能需要 Array.Reverse(bytes);
                if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
                rawValue = tag.DataType == "Float32"
                    ? BitConverter.ToSingle(bytes, 0)
                    : BitConverter.ToInt32(bytes, 0);
            }
            else
            {
                throw new ArgumentException($"未知数据类型: {tag.DataType}");
            }

            // 工程量换算：原始值 * 系数 + 偏移
            return (rawValue * tag.Scale) + tag.Offset;
        }

        /// <summary>把 2 个寄存器按字序（ABCD / CDAB）组合成 4 字节。</summary>
        private static byte[] CombineRegisters(ushort[] raw, TagConfig tag)
        {
            byte[] bytes = new byte[4];
            byte[] highWord = BitConverter.GetBytes(raw[0]);
            byte[] lowWord = BitConverter.GetBytes(raw[1]);

            if (tag.WordOrder == "ABCD") { bytes[0] = highWord[1]; bytes[1] = highWord[0]; bytes[2] = lowWord[1]; bytes[3] = lowWord[0]; }
            else if (tag.WordOrder == "CDAB") { bytes[0] = lowWord[1]; bytes[1] = lowWord[0]; bytes[2] = highWord[1]; bytes[3] = highWord[0]; }
            else throw new ArgumentException($"未知字序: {tag.WordOrder}，仅支持 ABCD / CDAB");
            return bytes;
        }

        public static int GetRegisterCount(string dataType) => (dataType is "Float32" or "Int32") ? 2 : 1;
    }
}
