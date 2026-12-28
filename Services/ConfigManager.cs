using System.Text.Json;
using ModbusAcquisitionSystem.Models;
namespace ModbusAcquisitionSystem.Services
{
    public static class ConfigManager
    {
        // 固定放在 exe 同目录：不随启动时的工作目录漂移
        private static readonly string ConfigPath = Path.Combine(AppContext.BaseDirectory, "config.json");

        public static string CurrentPath => ConfigPath;

        public enum LoadStatus { Missing, Loaded, Empty, Corrupt, IoError }
        public sealed record LoadResult(List<DeviceConfig> Devices, LoadStatus Status, string? BackupPath, string? Error);

        public static LoadResult LoadConfigWithStatus()
        {
            if (!File.Exists(ConfigPath))
                return new LoadResult(new List<DeviceConfig>(), LoadStatus.Missing, null, null);
            try
            {
                string json = File.ReadAllText(ConfigPath);
                var devices = JsonSerializer.Deserialize<List<DeviceConfig>>(json);
                if (devices == null)
                    throw new InvalidDataException("配置根节点为 null");
                if (!ConfigValidator.TryNormalize(devices))
                    throw new InvalidDataException("配置包含空设备或空点位");
                return new LoadResult(devices, devices.Count == 0 ? LoadStatus.Empty : LoadStatus.Loaded, null, null);
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException or NotSupportedException or InvalidDataException)
            {
                string? backup = null;
                try
                {
                    backup = $"{ConfigPath}.bad-{DateTime.Now:yyyyMMddHHmmss}";
                    File.Copy(ConfigPath, backup, true);
                }
                catch { }
                return new LoadResult(new List<DeviceConfig>(),
                    ex is IOException or UnauthorizedAccessException ? LoadStatus.IoError : LoadStatus.Corrupt,
                    backup, ex.Message);
            }
        }

        // 兼容旧调用：只取设备列表；需要区分损坏状态时用 LoadConfigWithStatus
        public static List<DeviceConfig> LoadConfig() => LoadConfigWithStatus().Devices;

        public static void SaveConfig(List<DeviceConfig> devices)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(devices, options);

            // 原子写：先写临时文件再替换，避免写一半断电/崩溃导致配置损坏
            string tmp = ConfigPath + ".tmp";
            File.WriteAllText(tmp, json);
            try
            {
                if (File.Exists(ConfigPath))
                {
                    File.Replace(tmp, ConfigPath, null);
                }
                else
                {
                    File.Move(tmp, ConfigPath);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FileNotFoundException)
            {
                // 目标被占用等场景的兜底：直接覆盖移动，仍失败则清理临时文件后上报
                try
                {
                    File.Move(tmp, ConfigPath, overwrite: true);
                }
                catch
                {
                    try { File.Delete(tmp); } catch { }
                    throw;
                }
            }
        }
    }
}
