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
                    var client = new TcpClient(config.IpAddress, config.TcpPort);
                    _master = ModbusIpMaster.CreateIp(client);
                    _transport = client;
                }
                _master.Transport.ReadTimeout = 1000;
                _master.Transport.Retries = 1;
                return true;
            }
            catch { Dispose(); return false; }
        }

        public ushort[] ReadHoldingRegisters(byte slaveId, ushort address, ushort count)
        {
            if (_master == null) throw new Exception("未连接");
            return _master.ReadHoldingRegisters(slaveId, address, count);
        }

        public void Dispose()
        {
            _master?.Dispose();
            _transport?.Dispose();
        }
    }
}
