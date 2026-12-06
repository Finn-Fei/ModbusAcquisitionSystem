using ModbusAcquisitionSystem.Models;
using System.Net.Sockets;

namespace ModbusAcquisitionSystem.Services
{
    public class PollingEngine
    {
        private CancellationTokenSource? _cts;
        private List<Task> _tasks = new();

        // UI 注册的事件：设备名, 点位对象, 解析后的值 (异常时为 null)
        public event Action<string, TagConfig, double?>? OnDataReceived;

        public void Start(IReadOnlyList<DeviceConfig> devices)
        {
            // 每次启动前，确保先取消之前可能还残留的旧任务
            Stop();

            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            var tasks = new List<Task>(devices.Count);

            foreach (var device in devices)
            {
                tasks.Add(Task.Run(() => PollDevice(device, token), token));
            }
            _tasks = tasks;
        }

        public void Stop()
        {
            var cts = _cts;
            if (cts == null) return;
            _cts = null;

            // 只发取消信号；Dispose 放到所有采集任务真正退出之后，
            // 避免任务里还在等待的 Task.Delay(..., token) 抛 ObjectDisposedException
            cts.Cancel();
            var tasks = _tasks.ToArray();
            _tasks = new List<Task>();
            _ = Task.WhenAll(tasks).ContinueWith(_ => cts.Dispose(), TaskScheduler.Default);
        }

        private async Task PollDevice(DeviceConfig device, CancellationToken token)
        {
            var conn = new DeviceConnection();
            bool linkDownNotified = false;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    // 未连接（首次或断线后）先尝试建连，失败则等一个扫描周期再试
                    if (!conn.Connected)
                    {
                        if (!conn.Connect(device))
                        {
                            if (!linkDownNotified)
                            {
                                OnDataReceived?.Invoke(device.Name, null!, null);
                                linkDownNotified = true;
                            }
                            // 重连尝试不能过频（避免 20 次/秒反复打开串口/发 TCP 连接）
                            await DelaySafe(Math.Max(device.ScanIntervalMs, 1000), token);
                            continue;
                        }
                        linkDownNotified = false;
                    }

                    // 在锁内取点位快照：避免采集运行中用户增删/清空点位导致枚举时 InvalidOperationException
                    List<TagConfig>? tags;
                    lock (device)
                    {
                        tags = device.Tags?.Where(t => t.Enabled).ToList();
                    }
                    if (tags == null || tags.Count == 0)
                    {
                        await DelaySafe(device.ScanIntervalMs, token);
                        continue;
                    }

                    bool linkLost = false;
                    foreach (var tag in tags)
                    {
                        if (token.IsCancellationRequested) return;
                        try
                        {
                            int count = DataDecoder.GetRegisterCount(tag.DataType);
                            ushort[] raw = conn.ReadRegisters(device.SlaveId, tag.Address, (ushort)count, tag.FunctionCode);
                            double val = DataDecoder.Decode(raw, tag);
                            OnDataReceived?.Invoke(device.Name, tag, val);
                        }
                        catch (Exception ex)
                        {
                            OnDataReceived?.Invoke(device.Name, tag, null); // 采集失败
                            if (IsLinkError(ex))
                            {
                                // 传输层/连接已坏：断开，本轮结束后按重连流程处理
                                linkLost = true;
                                break;
                            }
                            // 协议层单点位错误（如非法地址），不影响同设备其它点位
                        }
                    }

                    if (linkLost)
                    {
                        conn.Dispose();
                    }
                    await DelaySafe(device.ScanIntervalMs, token);
                }
            }
            catch (OperationCanceledException)
            {
                // 正常停止
            }
            finally
            {
                conn.Dispose();
            }
        }

        private static bool IsLinkError(Exception ex) =>
            // TimeoutException：RTU 掉电/断线时 SerialPort.Read 超时抛出，属于链路故障，必须触发重连
            ex is IOException or TimeoutException or SocketException or InvalidOperationException or ObjectDisposedException;

        private static async Task DelaySafe(int milliseconds, CancellationToken token)
        {
            try
            {
                await Task.Delay(Math.Max(milliseconds, 50), token);
            }
            catch (OperationCanceledException)
            {
                // 停止时正常退出
            }
        }
    }
}
