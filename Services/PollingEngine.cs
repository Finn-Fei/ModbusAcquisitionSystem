using ModbusAcquisitionSystem.Models;

namespace ModbusAcquisitionSystem.Services
{
    public class PollingEngine
    {
        private CancellationTokenSource? _cts;
        // UI 注册的事件：设备名, 点位对象, 解析后的值 (异常时为 null)
        public event Action<string, TagConfig, double?>? OnDataReceived;

        public void Start(List<DeviceConfig> devices)
        {
            // 每次启动前，确保先取消之前可能还残留的旧任务
            Stop();

            _cts = new CancellationTokenSource();
            // 关键：用局部变量抓取当前 Token
            var token = _cts.Token;

            foreach (var device in devices)
            {
                // 使用局部变量 token
                Task.Run(() => PollDevice(device, token), token);
            }
        }

        public void Stop()
        {
            if (_cts != null)
            {
                _cts.Cancel();  // 1. 发出取消信号
                _cts.Dispose(); // 2. 释放系统资源
                _cts = null;    // 3. 置空，方便下次 Start 判断
            }
        }

        private async Task PollDevice(DeviceConfig device, CancellationToken token)
        {
            using var conn = new DeviceConnection();
            if (!conn.Connect(device))
            {
                OnDataReceived?.Invoke(device.Name, null!, null);
                return;
            }

            while (!token.IsCancellationRequested)
            {
                // 【关键修复】：如果设备没点位，别去读了，直接休眠
                if (device.Tags == null || device.Tags.Count == 0)
                {
                    await Task.Delay(1000, token);
                    continue;
                }
                foreach (var tag in device.Tags)
                {
                    try
                    {
                        int count = DataDecoder.GetRegisterCount(tag.DataType);
                        ushort[] raw = conn.ReadHoldingRegisters(device.SlaveId, tag.Address, (ushort)count);
                        double val = DataDecoder.Decode(raw, tag);
                        OnDataReceived?.Invoke(device.Name, tag, val);
                    }
                    catch
                    {
                        OnDataReceived?.Invoke(device.Name, tag, null); // 采集失败
                    }
                }
                await Task.Delay(device.ScanIntervalMs, token);
            }
        }
    }
}
