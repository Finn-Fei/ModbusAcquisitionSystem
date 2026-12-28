using ModbusAcquisitionSystem.Models;
using System.Diagnostics;
using System.Net.Sockets;

namespace ModbusAcquisitionSystem.Services
{
    public sealed record SampleEventArgs(
        string SessionId, string DeviceId, string DeviceName,
        string TagId, TagConfig Tag, double? Value, DateTime Timestamp);

    public sealed record DeviceStatusEventArgs(
        string SessionId, string DeviceId, string DeviceName, string Status, DateTime Timestamp);

    public class PollingEngine
    {
        private sealed class Runner
        {
            public DeviceConfig Device = null!;
            public DeviceConnection Connection = new();
            public CancellationTokenSource Cts = null!;
            public Task Task = Task.CompletedTask;
            public string SessionId = "";
            public long Generation;
            public volatile bool Active = true;
        }

        private readonly SemaphoreSlim _lifecycle = new(1, 1);
        private readonly List<Runner> _runners = new();
        private readonly object _gate = new();
        // 发布锁：停止/停用在改变状态后获取该锁，保证返回后不会再有在途事件回调
        private readonly object _emitGate = new();
        private CancellationTokenSource? _cts;
        private volatile string _sessionId = "";
        private long _generation;
        private long _activeGeneration;
        private volatile bool _sessionActive;

        public event Action<SampleEventArgs>? OnSample;
        public event Action<DeviceStatusEventArgs>? OnStatus;

        public bool IsRunning => _sessionActive;

        public string Start(IReadOnlyList<DeviceConfig> devices)
            => Task.Run(() => StartAsync(devices)).GetAwaiter().GetResult();

        /// <summary>启动新会话；若旧会话仍在退出，会先等待其停止，避免两轮轮询并存。</summary>
        public async Task<string> StartAsync(IReadOnlyList<DeviceConfig> devices, string? sessionId = null)
        {
            ArgumentNullException.ThrowIfNull(devices);
            await _lifecycle.WaitAsync().ConfigureAwait(false);
            try
            {
                await StopCoreAsync().ConfigureAwait(false);
                return StartNew(devices, sessionId);
            }
            finally
            {
                _lifecycle.Release();
            }
        }

        /// <summary>停止当前会话，主动断开连接并等待任务退出（最多等待 8 秒）。</summary>
        public async Task StopAsync()
        {
            await _lifecycle.WaitAsync().ConfigureAwait(false);
            try
            {
                await StopCoreAsync().ConfigureAwait(false);
            }
            finally
            {
                _lifecycle.Release();
            }
        }

        private string StartNew(IReadOnlyList<DeviceConfig> devices, string? sessionId)
        {
            if (devices.Any(d => d == null))
                throw new ArgumentException("设备列表中包含空项", nameof(devices));

            var cts = new CancellationTokenSource();
            string sid = string.IsNullOrWhiteSpace(sessionId) ? Guid.NewGuid().ToString("N") : sessionId;
            long generation = ++_generation;
            var runners = devices.Select(device => new Runner
            {
                Device = device,
                Cts = CancellationTokenSource.CreateLinkedTokenSource(cts.Token),
                SessionId = sid,
                Generation = generation
            }).ToArray();

            lock (_gate)
            {
                _cts = cts;
                _runners.AddRange(runners);
                _sessionId = sid;
                Volatile.Write(ref _activeGeneration, generation);
                _sessionActive = true;
            }

            foreach (var runner in runners)
            {
                runner.Task = Task.Run(() => PollDevice(runner, runner.Cts.Token), CancellationToken.None);
            }
            return sid;
        }

        private async Task StopCoreAsync()
        {
            Runner[] runners;
            CancellationTokenSource? cts;
            lock (_gate)
            {
                cts = _cts;
                _cts = null;
                runners = _runners.ToArray();
                _runners.Clear();
                _sessionActive = false;
                _sessionId = "";
                Volatile.Write(ref _activeGeneration, 0);
                foreach (var r in runners) r.Active = false;
            }

            if (cts == null && runners.Length == 0) return;

            try { cts?.Cancel(); } catch { }
            foreach (var r in runners)
            {
                try { r.Cts.Cancel(); } catch { }
                // Abort 同时解决“阻塞中的读写”和“Abort 与 Connect 发布连接之间的竞态”
                r.Connection.Abort();
            }
            // 等待已通过 CanEmit 检查的在途事件发布完成，之后不会再有旧会话回调
            lock (_emitGate) { }

            var tasks = runners.Select(r => r.Task).ToArray();
            if (tasks.Length > 0)
            {
                try { await Task.WhenAll(tasks).WaitAsync(TimeSpan.FromSeconds(8)).ConfigureAwait(false); }
                catch (TimeoutException) { /* 已主动断连；迟到的任务由 Active=false 与代际号隔离 */ }
                catch (Exception) { /* 单个任务异常不应阻断停止 */ }
            }

            foreach (var r in runners)
            {
                if (r.Task.IsCompleted) r.Cts.Dispose();
                else _ = r.Task.ContinueWith(_ => r.Cts.Dispose(), CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            }
            if (cts != null)
            {
                var all = Task.WhenAll(tasks);
                _ = all.ContinueWith(_ => cts.Dispose(), CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            }
        }

        /// <summary>运行中停用/启用设备。所有设备在会话启动时都有 Runner，初始禁用的设备也可随后启用。</summary>
        public void SetDeviceEnabled(string deviceId, bool enabled)
        {
            Runner? runner;
            lock (_gate) { runner = _runners.FirstOrDefault(r => r.Device.Id == deviceId); }
            if (runner == null || !runner.Active) return;
            if (!enabled)
            {
                runner.Connection.Abort();
                // 等在途读取/事件发布结束；enabled=false 后不会再产生该设备样本
                lock (_emitGate) { }
            }
        }

        /// <summary>删除设备时彻底停止其任务。</summary>
        public void StopDevice(string deviceId)
        {
            Runner? runner;
            lock (_gate)
            {
                runner = _runners.FirstOrDefault(r => r.Device.Id == deviceId);
                if (runner != null) _runners.Remove(runner);
            }
            if (runner == null) return;
            runner.Active = false;
            try { runner.Cts.Cancel(); } catch { }
            runner.Connection.Abort();
            if (runner.Task.IsCompleted) runner.Cts.Dispose();
            else runner.Task.ContinueWith(_ => runner.Cts.Dispose(), CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }

        private async Task PollDevice(Runner runner, CancellationToken token)
        {
            var device = runner.Device;
            var conn = runner.Connection;
            bool linkDownNotified = false;
            bool wasConnected = false;
            bool disabledNotified = false;
            try
            {
                while (!token.IsCancellationRequested && runner.Active)
                {
                    // 运行中取消启用：立即断开并停止本轮连接与读取；重新启用后继续
                    if (!device.Enabled)
                    {
                        if (!disabledNotified)
                        {
                            EmitStatus(runner, "已停用");
                            conn.Abort();
                            disabledNotified = true;
                        }
                        await DelaySafe(500, token);
                        continue;
                    }
                    disabledNotified = false;

                    var roundStart = Stopwatch.StartNew();
                    if (!conn.Connected)
                    {
                        if (!conn.Connect(device, token))
                        {
                            if (token.IsCancellationRequested || !runner.Active) return;
                            if (!device.Enabled) continue; // 用户在连接过程中停用：不要误报“连接失败”
                            if (!linkDownNotified)
                            {
                                EmitStatus(runner, device.IsTcpServer ? "等待设备连入" : "连接失败，重试中…");
                                EmitSample(runner, null!, null, DateTime.Now);
                                linkDownNotified = true;
                            }
                            await DelaySafe(Math.Max(device.ScanIntervalMs, 1000), token);
                            continue;
                        }
                        // 连接建立的瞬间用户可能已停用设备：不要上报“已连接”，立即断开并回到停用等待
                        if (!device.Enabled || token.IsCancellationRequested || !runner.Active)
                        {
                            conn.Abort();
                            continue;
                        }
                        EmitStatus(runner, wasConnected ? "已重新连接" : "已连接");
                        wasConnected = true;
                        linkDownNotified = false;
                    }

                    List<TagConfig>? tags;
                    lock (device)
                        tags = device.Tags?.Where(t => t.Enabled).ToList();

                    bool linkLost = false;
                    if (tags != null)
                    {
                        foreach (var tag in tags)
                        {
                            if (token.IsCancellationRequested || !runner.Active) return;
                            if (!device.Enabled) { conn.Abort(); break; }
                            try
                            {
                                int count = DataDecoder.GetRegisterCount(tag.DataType);
                                ushort[] raw = conn.ReadRegisters(device.SlaveId, tag.Address, (ushort)count, tag.FunctionCode);
                                double val = DataDecoder.Decode(raw, tag);
                                EmitSample(runner, tag, val, DateTime.Now);
                            }
                            catch (OperationCanceledException) { return; }
                            catch (Exception ex)
                            {
                                if (token.IsCancellationRequested || !runner.Active || !device.Enabled) return;
                                EmitSample(runner, tag, null, DateTime.Now);
                                if (IsLinkError(ex)) { linkLost = true; break; }
                            }
                        }
                    }

                    if (linkLost)
                    {
                        EmitStatus(runner, "连接断开，自动重连中…");
                        conn.Abort();
                        wasConnected = true;
                    }

                    // 固定周期语义：间隔从本轮开始计时，扣除本轮请求耗时（最少保留 20ms 让出 CPU）
                    int elapsed = (int)roundStart.ElapsedMilliseconds;
                    int wait = Math.Max(20, device.ScanIntervalMs - elapsed);
                    await DelaySafe(wait, token);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) when (runner.Active && !token.IsCancellationRequested)
            {
                try { EmitStatus(runner, $"采集任务异常：{ex.Message}"); } catch { }
            }
            finally { conn.Dispose(); }
        }

        private void EmitSample(Runner runner, TagConfig? tag, double? value, DateTime ts)
        {
            lock (_emitGate)
            {
                if (!CanEmit(runner) || !runner.Device.Enabled) return;
                OnSample?.Invoke(new SampleEventArgs(runner.SessionId, runner.Device.Id, runner.Device.Name,
                    tag?.Id ?? "", tag!, value, ts));
            }
        }

        private void EmitStatus(Runner runner, string status)
        {
            lock (_emitGate)
            {
                if (!CanEmit(runner)) return;
                OnStatus?.Invoke(new DeviceStatusEventArgs(runner.SessionId, runner.Device.Id, runner.Device.Name, status, DateTime.Now));
            }
        }

        private bool CanEmit(Runner runner) =>
            _sessionActive && runner.Active &&
            runner.Generation == Volatile.Read(ref _activeGeneration) &&
            string.Equals(runner.SessionId, _sessionId, StringComparison.Ordinal);

        private static bool IsLinkError(Exception ex) =>
            ex is IOException or TimeoutException or SocketException or InvalidOperationException or ObjectDisposedException or UnauthorizedAccessException;

        private static async Task DelaySafe(int milliseconds, CancellationToken token)
        {
            try { await Task.Delay(Math.Max(milliseconds, 20), token).ConfigureAwait(false); }
            catch (OperationCanceledException) { }
        }
    }
}
