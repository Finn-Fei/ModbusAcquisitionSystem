using Modbus.Device;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using ModbusAcquisitionSystem.Models;

namespace ModbusAcquisitionSystem.Services
{
    public class DeviceConnection : IDisposable
    {
        private readonly object _gate = new();
        private IModbusMaster? _master;
        private IDisposable? _transport;
        private TcpListener? _listener;
        private TcpClient? _tcpClient;
        private SerialPort? _serialPort;
        private int _abortVersion;
        private bool _disposed;

        public bool Connected
        {
            get { lock (_gate) return _master != null; }
        }

        /// <summary>
        /// 中断当前连接/读写，可重复调用；之后仍可重新 Connect（用于断线重连）。
        /// 版本号保证“Abort 与 Connect 同时发生”时，迟到的连接结果不会重新发布。
        /// </summary>
        public void Abort()
        {
            IModbusMaster? master;
            IDisposable? transport;
            TcpListener? listener;
            TcpClient? tcp;
            SerialPort? serial;
            lock (_gate)
            {
                _abortVersion++;
                master = _master;
                transport = _transport;
                listener = _listener;
                tcp = _tcpClient;
                serial = _serialPort;
                _master = null;
                _transport = null;
                _listener = null;
                _tcpClient = null;
                _serialPort = null;
            }

            try { listener?.Stop(); } catch { }
            try { tcp?.Close(); } catch { }
            try { serial?.Close(); } catch { }
            try { master?.Dispose(); } catch { }
            try { transport?.Dispose(); } catch { }
        }

        public bool Connect(DeviceConfig config, CancellationToken token = default)
        {
            if (config == null || token.IsCancellationRequested) return false;

            int version;
            lock (_gate)
            {
                if (_disposed) return false;
                version = _abortVersion;
            }

            SerialPort? serial = null;
            TcpClient? tcp = null;
            TcpListener? listener = null;
            IDisposable? transport = null;
            IModbusMaster? master = null;
            try
            {
                if (config.IsRtu) // RTU / RS485 / RS422 统一走串口
                {
                    serial = new SerialPort(config.PortName, config.BaudRate, Parity.None, 8, StopBits.One);
                    serial.ReadTimeout = 1000;
                    serial.WriteTimeout = 1000;
                    serial.Open();
                    transport = serial;
                    master = ModbusSerialMaster.CreateRtu(serial);
                }
                else if (config.IsTcpServer)
                {
                    // 服务器模式：本机监听，等设备主动连入；超时未连入返回 false，由轮询引擎按周期重试
                    tcp = AcceptClient(config, TimeSpan.FromSeconds(3), token, out listener);
                    if (tcp == null) return false;
                    transport = tcp;
                    master = ModbusIpMaster.CreateIp(tcp);
                }
                else
                {
                    // 带超时/取消建连：目标不可达时不能无限阻塞轮询线程；主机名由 TcpClient 正常解析
                    tcp = new TcpClient();
                    tcp.ConnectAsync(config.IpAddress, config.TcpPort)
                        .WaitAsync(TimeSpan.FromSeconds(3), token)
                        .GetAwaiter().GetResult();
                    transport = tcp;
                    master = ModbusIpMaster.CreateIp(tcp);
                }

                token.ThrowIfCancellationRequested();
                master.Transport.ReadTimeout = 1000;
                master.Transport.WriteTimeout = 1000;
                master.Transport.Retries = 1;
                // 从站持续返回 06（忙）时也受重试次数约束，避免无限卡住停止流程
                master.Transport.SlaveBusyUsesRetryCount = true;

                lock (_gate)
                {
                    if (_disposed || token.IsCancellationRequested || version != _abortVersion)
                    {
                        CloseLocals(master, transport, tcp, serial, listener);
                        return false;
                    }

                    _master = master;
                    _transport = transport;
                    _tcpClient = tcp;
                    _serialPort = serial;
                    _listener = null;
                }
                return true;
            }
            catch (OperationCanceledException) { CloseLocals(master, transport, tcp, serial, listener); return false; }
            catch
            {
                // 单次连接失败不是最终 Dispose：关闭本轮资源后允许下一轮重连
                CloseLocals(master, transport, tcp, serial, listener);
                return false;
            }
        }

        /// <summary>服务器模式：在本地地址监听并等待设备连入。超时/取消返回 null，监听器在 finally 中释放。</summary>
        private static TcpClient? AcceptClient(DeviceConfig config, TimeSpan timeout,
            CancellationToken token, out TcpListener? publishedListener)
        {
            publishedListener = null;
            try
            {
                IPAddress addr = ResolveListenAddress(config.IpAddress);
                var listener = new TcpListener(addr, config.TcpPort);
                publishedListener = listener;
                listener.Start();
                try
                {
                    var acceptTask = listener.AcceptTcpClientAsync();
                    try
                    {
                        // WaitAsync 只结束等待；listener.Stop 会让底层 Accept 完成并被观察
                        return acceptTask.WaitAsync(timeout, token).GetAwaiter().GetResult();
                    }
                    catch (TimeoutException)
                    {
                        CloseLateAcceptedClient(acceptTask);
                        return null;
                    }
                    catch (OperationCanceledException)
                    {
                        CloseLateAcceptedClient(acceptTask);
                        return null;
                    }
                    catch
                    {
                        CloseLateAcceptedClient(acceptTask);
                        return null;
                    }
                }
                finally
                {
                    try { listener.Stop(); } catch { }
                    publishedListener = null;
                }
            }
            catch
            {
                try { publishedListener?.Stop(); } catch { }
                publishedListener = null;
                return null;
            }
        }

        private static IPAddress ResolveListenAddress(string? host)
        {
            if (string.IsNullOrWhiteSpace(host) || host == "0.0.0.0") return IPAddress.Any;
            host = host.Trim();
            if (IPAddress.TryParse(host, out var ip)) return ip;

            // 服务器模式也允许 localhost/本机主机名；优先 IPv4，避免监听 ::1 后 IPv4 设备连不入
            var addresses = Dns.GetHostAddresses(host);
            return addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                   ?? addresses.FirstOrDefault()
                   ?? throw new SocketException((int)SocketError.HostNotFound);
        }

        private static void CloseLateAcceptedClient(Task<TcpClient> task)
        {
            // WaitAsync 超时/取消不代表底层 Accept 失败；若它随后成功，必须关闭迟到接入的 socket
            task.ContinueWith(t =>
            {
                if (t.Status == TaskStatus.RanToCompletion)
                {
                    try { t.Result.Close(); } catch { }
                }
                _ = t.Exception; // 观察异常，避免 UnobservedTaskException
            }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }

        private static void CloseLocals(IModbusMaster? master, IDisposable? transport,
            TcpClient? tcp, SerialPort? serial, TcpListener? listener)
        {
            try { listener?.Stop(); } catch { }
            try { tcp?.Close(); } catch { }
            try { serial?.Close(); } catch { }
            try { master?.Dispose(); } catch { }
            try { transport?.Dispose(); } catch { }
        }

        /// <summary>按点位配置的功能码读取寄存器：03 = 保持寄存器，04 = 输入寄存器。</summary>
        public ushort[] ReadRegisters(byte slaveId, ushort address, ushort count, string functionCode)
        {
            IModbusMaster? master;
            lock (_gate) master = _master;
            if (master == null) throw new InvalidOperationException("未连接");

            // 严格校验：非法功能码不得静默按 03 读取（否则会把保持寄存器误当输入寄存器）
            return (functionCode?.Trim()) switch
            {
                "03" => master.ReadHoldingRegisters(slaveId, address, count),
                "04" => master.ReadInputRegisters(slaveId, address, count),
                _ => throw new ArgumentException($"不支持的功能码“{functionCode}”，仅支持 03/04")
            };
        }

        public void Dispose()
        {
            lock (_gate) _disposed = true;
            Abort();
        }
    }
}
