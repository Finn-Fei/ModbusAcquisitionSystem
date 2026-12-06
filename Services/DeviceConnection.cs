using Modbus.Device;
using System.IO.Ports;
using System.Net.Sockets;
using ModbusAcquisitionSystem.Models;

namespace ModbusAcquisitionSystem.Services
{
    public class DeviceConnection : IDisposable
    {
        private IModbusMaster? _master;
        private IDisposable? _transport;

        public bool Connected => _master != null;

        public bool Connect(DeviceConfig config)
        {
            try
            {
                if (config.ConnectionType == "RTU")
                {
                    var port = new SerialPort(config.PortName, config.BaudRate, Parity.None, 8, StopBits.One);
                    port.ReadTimeout = 1000;
                    port.Open();
                    _master = ModbusSerialMaster.CreateRtu(port);
                    _transport = port;
                }
                else
                {
                    // 带超时建连：目标不可达时不能无限阻塞轮询线程
                    var client = new TcpClient();
                    try
                    {
                        if (!client.ConnectAsync(config.IpAddress, config.TcpPort).Wait(TimeSpan.FromSeconds(3)))
                        {
                            client.Dispose();
                            return false;
                        }
                    }
                    catch
                    {
                        client.Dispose();
                        return false;
                    }
                    _master = ModbusIpMaster.CreateIp(client);
                    _transport = client;
                }
                _master.Transport.ReadTimeout = 1000;
                _master.Transport.Retries = 1;
                return true;
            }
            catch { Dispose(); return false; }
        }

        /// <summary>按点位配置的功能码读取寄存器：03 = 保持寄存器，04 = 输入寄存器。</summary>
        public ushort[] ReadRegisters(byte slaveId, ushort address, ushort count, string functionCode)
        {
            if (_master == null) throw new Exception("未连接");
            // 宽松匹配：兼容配置里手写的 " 04"、带说明的历史写法
            return (functionCode?.Trim() ?? "03") == "04"
                ? _master.ReadInputRegisters(slaveId, address, count)
                : _master.ReadHoldingRegisters(slaveId, address, count);
        }

        public void Dispose()
        {
            try { _master?.Dispose(); } catch { }
            try { _transport?.Dispose(); } catch { }
            _master = null;
            _transport = null;
        }
    }
}
