using System.Text.Json;
using ModbusAcquisitionSystem.Models;
namespace ModbusAcquisitionSystem.Services
{
    public static class ConfigManager
    {
        // 固定放在 exe 同目录：不随启动时的工作目录漂移
        private static readonly string ConfigPath = Path.Combine(AppContext.BaseDirectory, "config.json");

        public static string CurrentPath => ConfigPath;

        public static List<DeviceConfig> LoadConfig()
        {
            if (!File.Exists(ConfigPath)) return new List<DeviceConfig>();
            try
            {
                string json = File.ReadAllText(ConfigPath);
                return JsonSerializer.Deserialize<List<DeviceConfig>>(json) ?? new List<DeviceConfig>();
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
            {
                // 配置文件损坏：先把坏文件备份留证，再按空配置启动，避免程序起不来
                try { File.Copy(ConfigPath, $"{ConfigPath}.bad-{DateTime.Now:yyyyMMddHHmmss}", true); } catch { }
                return new List<DeviceConfig>();
            }
        }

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
