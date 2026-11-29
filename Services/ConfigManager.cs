using System.Text.Json;
using ModbusAcquisitionSystem.Models;
namespace ModbusAcquisitionSystem.Services
{
    public static class ConfigManager
    {
        private static readonly string ConfigPath = "config.json";

        public static List<DeviceConfig> LoadConfig()
        {
            if (!File.Exists(ConfigPath)) return new List<DeviceConfig>();
            string json = File.ReadAllText(ConfigPath);
            return JsonSerializer.Deserialize<List<DeviceConfig>>(json) ?? new List<DeviceConfig>();
        }

        public static void SaveConfig(List<DeviceConfig> devices)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(devices, options);
            File.WriteAllText(ConfigPath, json);
        }
    }
}
