using ModbusAcquisitionSystem.Models;

namespace ModbusAcquisitionSystem.Services
{
    /// <summary>配置语义校验：在保存/启动前拦截会导致错误采集或 UI 异常的值。</summary>
    public static class ConfigValidator
    {
        public sealed record Issue(string DeviceName, string? TagName, string Message)
        {
            public string Display => TagName == null
                ? $"设备「{DeviceName}」：{Message}"
                : $"设备「{DeviceName}」/ 点位「{TagName}」：{Message}";
        }

        public static List<Issue> Validate(IEnumerable<DeviceConfig> devices, bool forStart,
            IReadOnlyDictionary<string, List<TagConfig>>? tagsByName = null)
        {
            var issues = new List<Issue>();
            var list = devices?.Where(d => d != null).ToList() ?? new List<DeviceConfig>();

            // 空项无法安全绑定/采集，必须明确报告而不是在名称比较时抛 NullReferenceException
            if (devices != null && devices.Any(d => d == null))
                issues.Add(new Issue("(空设备)", null, "设备列表中存在空项，请删除或修复 config.json"));

            foreach (var d in list)
            {
                string dn = string.IsNullOrWhiteSpace(d.Name) ? "(未命名)" : d.Name.Trim();
                if (string.IsNullOrWhiteSpace(d.Name))
                    issues.Add(new Issue(dn, null, "设备名不能为空"));
                if (list.Any(x => !ReferenceEquals(x, d) && string.Equals(x.Name?.Trim(), d.Name?.Trim(), StringComparison.Ordinal)))
                    issues.Add(new Issue(dn, null, "设备名重复，必须唯一"));

                if (d.ConnectionType is not ("RTU" or "RS485" or "RS422" or "TCP"))
                    issues.Add(new Issue(dn, null, $"未知连接类型“{d.ConnectionType}”"));

                if (d.IsRtu)
                {
                    if (string.IsNullOrWhiteSpace(d.PortName))
                        issues.Add(new Issue(dn, null, "串口名称不能为空"));
                    if (d.BaudRate <= 0)
                        issues.Add(new Issue(dn, null, "波特率必须大于 0"));
                    // Modbus RTU 从站地址有效范围 1–247；0 为广播，不能用于读取
                    if (d.SlaveId is < 1 or > 247)
                        issues.Add(new Issue(dn, null, "RTU 从站地址必须在 1–247 之间"));
                }
                else if (d.ConnectionType == "TCP")
                {
                    if (string.IsNullOrWhiteSpace(d.IpAddress))
                        issues.Add(new Issue(dn, null, d.IsTcpServer ? "监听地址不能为空（0.0.0.0 表示全部网卡）" : "设备 IP/主机名不能为空"));
                    else if (!System.Net.IPAddress.TryParse(d.IpAddress.Trim(), out _) &&
                             Uri.CheckHostName(d.IpAddress.Trim()) != UriHostNameType.Dns)
                        issues.Add(new Issue(dn, null, $"IP/主机名“{d.IpAddress}”格式不正确"));
                    if (d.TcpPort is < 1 or > 65535)
                        issues.Add(new Issue(dn, null, "TCP 端口必须在 1–65535 之间"));
                    if (d.TcpMode is not ("客户端" or "服务器"))
                        issues.Add(new Issue(dn, null, "TCP 模式必须是“客户端”或“服务器”"));
                    // TCP 的 Unit Identifier 是 byte（0–255），与 RTU 的 1–247 从站地址约束不同；此处不套用 RTU 规则
                }

                // 不设主观的上限；引擎每轮至少让出 20ms，小于该值的配置无法按字面执行
                if (d.ScanIntervalMs < 20)
                    issues.Add(new Issue(dn, null, "采集周期不能小于 20 ms"));

                var tagNames = new HashSet<string>(StringComparer.Ordinal);
                var tags = tagsByName != null && tagsByName.TryGetValue(d.Name?.Trim() ?? "", out var candidate)
                    ? candidate
                    : d.Tags;
                if (tags != null && tags.Any(t => t == null))
                    issues.Add(new Issue(dn, "(空点位)", "点位列表中存在空项，请删除或修复 config.json"));
                foreach (var t in (tags ?? new List<TagConfig>()).Where(t => t != null))
                {
                    string tn = string.IsNullOrWhiteSpace(t.Name) ? "(未命名)" : t.Name.Trim();
                    if (string.IsNullOrWhiteSpace(t.Name))
                        issues.Add(new Issue(dn, tn, "点位名不能为空"));
                    if (!tagNames.Add(t.Name?.Trim() ?? ""))
                        issues.Add(new Issue(dn, tn, "同一设备内点位名重复"));

                    if (t.FunctionCode?.Trim() is not ("03" or "04"))
                        issues.Add(new Issue(dn, tn, $"功能码“{t.FunctionCode}”无效，仅支持 03/04"));
                    if (t.DataType is not ("Int16" or "UInt16" or "Int32" or "Float32"))
                        issues.Add(new Issue(dn, tn, $"数据类型“{t.DataType}”不受支持"));
                    if (t.DataType is "Int32" or "Float32" && t.WordOrder is not ("ABCD" or "CDAB"))
                        issues.Add(new Issue(dn, tn, $"32 位数据的字序“{t.WordOrder}”无效，仅支持 ABCD/CDAB"));
                    if (t.Decimals is < 0 or > 15)
                        issues.Add(new Issue(dn, tn, "小数位必须在 0–15 之间"));
                    if (!double.IsFinite(t.Scale) || !double.IsFinite(t.Offset))
                        issues.Add(new Issue(dn, tn, "系数和偏移必须是有限数值"));
                }
            }

            if (forStart)
            {
                // 一个串口同一时刻只能由一个主站独占；同口多从站需要总线调度器，当前明确禁止并行配置
                var portGroups = list.Where(d => d.Enabled && d.IsRtu)
                    .GroupBy(d => d.PortName?.Trim() ?? "", StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1);
                foreach (var g in portGroups)
                    issues.Add(new Issue(g.First().Name, null,
                        $"串口 {g.Key} 被 {g.Count()} 台启用设备共用。当前一个串口只能运行一个采集连接，请合并为一台设备或改用不同串口（同总线多从站需后续总线调度支持）"));
            }
            return issues;
        }

        /// <summary>
        /// 加载旧配置后补齐稳定 ID 与空集合。返回 false 表示存在 null 设备/点位等无法安全规范化的结构，
        /// 调用方应按“配置损坏”处理，不能继续绑定或保存，避免覆盖现场。
        /// </summary>
        public static bool TryNormalize(IEnumerable<DeviceConfig>? devices)
        {
            if (devices == null) return false;
            // ID 是运行时关联键：空值或复制配置造成的重复值都必须换成新值，否则实时行/曲线/统计会串位
            var deviceIds = new HashSet<string>(StringComparer.Ordinal);
            var tagIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (var d in devices)
            {
                if (d == null) return false;
                if (string.IsNullOrWhiteSpace(d.Id) || !deviceIds.Add(d.Id))
                    d.Id = NewUniqueId(deviceIds);
                d.Tags ??= new List<TagConfig>();
                foreach (var t in d.Tags)
                {
                    if (t == null) return false;
                    if (string.IsNullOrWhiteSpace(t.Id) || !tagIds.Add(t.Id))
                        t.Id = NewUniqueId(tagIds);
                }
            }
            return true;
        }

        private static string NewUniqueId(HashSet<string> used)
        {
            string id;
            do { id = Guid.NewGuid().ToString("N"); } while (!used.Add(id));
            return id;
        }

        /// <summary>兼容调用：无法规范化时抛 <see cref="InvalidDataException"/>。</summary>
        public static void Normalize(IEnumerable<DeviceConfig> devices)
        {
            if (!TryNormalize(devices)) throw new InvalidDataException("配置中包含 null 设备或点位");
        }
    }
}
