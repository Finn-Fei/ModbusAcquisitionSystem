# ModbusAcquisitionSystem

一个基于 **.NET 10 + WinForms** 的 Modbus 数据采集与实时监控上位机。支持串口 RTU / 以太网 TCP 两种连接方式，覆盖从设备配置、点位配置、实时曲线监控到历史报表导出的完整链路，并内置三套可一键切换的 UI 皮肤。

> 面向实验室、工控现场的小型采集场景：不用装数据库、不用配服务端，双击运行，配置文件就是数据源。

## 下载与运行

不想装开发环境，直接拿现成的：[**Releases**](https://github.com/Icemoon1115/ModbusAcquisitionSystem/releases)

| 包 | 大小 | 适用场景 |
|---|---|---|
| `ModbusAcquisitionSystem-*-win-x64-standalone.zip` | 约 53 MB | 自带 .NET 10 运行时，解压双击即用（**推荐**） |
| `ModbusAcquisitionSystem-*-win-x64-framework-dependent.zip` | 约 10 MB | 已装 [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) 的机器选它 |

解压后目录里就三样东西：`ModbusAcquisitionSystem.exe`、`config.example.json`、`README.txt`（内含首次使用步骤与常见问题）。首次启动会在 exe 同目录生成 `config.json`。

> 程序未做数字签名，个别杀毒软件会拦截未签名 exe，加白名单即可；源码完全公开，可自行编译核对。

## 界面预览

### 浅色主题（默认）

| 设备配置 | 寄存器配置 |
| :---: | :---: |
| ![设备配置](docs/screenshots/device.png) | ![寄存器配置](docs/screenshots/register.png) |

| 实时监控 | 数据报表 |
| :---: | :---: |
| ![实时监控](docs/screenshots/monitor.png) | ![数据报表](docs/screenshots/report.png) |

### 深色 / 工业绿

| 深色主题 | 工业绿主题 |
| :---: | :---: |
| ![深色主题](docs/screenshots/theme-dark.png) | ![工业绿主题](docs/screenshots/theme-industrial.png) |

> 截图中的数据由本地 Modbus TCP 模拟从站产生，不是真实设备。

## 功能特性

### 设备与点位管理
- 设备表：启用开关、连接状态、连接类型（RTU / RS485 / RS422 / TCP）、串口与波特率、IP 与端口、从站地址、扫描周期
- RTU/RS485/RS422 均使用 Modbus RTU；同一串口只能配置一台启用设备（多从站总线共享调度暂未实现，启动校验会拦截）
- 仅支持自动收发方向控制的 RS485/USB 转换器；需要软件 RTS 切换方向的转换器暂不支持
- 采集周期为固定周期间隔：程序会扣除本轮请求耗时，尽量按设定周期运行；请求超时/重试仍会延长实际周期。允许的最小值为 20 ms，不设主观上限
- RTU 从站地址范围为 1–247；TCP 的 Unit Identifier 为单字节 0–255，不套用 RTU 地址范围
- 「启用」列控制该设备是否参与采集，未勾选的设备不会被采集；「连接状态」列实时显示未连接/已连接/连接失败/重连中等
- 设备列表下方是「运行日志」面板：显示每台设备的连接、断线、重连和采集启停等运行信息，可一键清空
- 连接类型决定显示哪些列：全 RTU 的列表只显示「串口名称/波特率」，全 TCP 的只显示「TCP模式/IP地址/端口」，混合列表则全部显示（无效格子按行灰度）。IP/端口的语义由行内「TCP模式」决定，表头不随选中行变化
- TCP 分两种模式（「TCP模式」列选择）：
  - **客户端**：本机主动连接设备，IP/端口是设备的（最常用）
  - **服务器**：本机监听端口，设备主动连入后采集（适用于设备在 NAT 后、由设备拨入的场景），此时 IP/端口为监听地址
- 点位表：寄存器地址、数据类型（Int16 / UInt16 / Int32 / Float32）、字序（ABCD / CDAB）、系数与偏移、单位、小数位、启用开关
- 配置持久化到 exe 同目录的 `config.json`，纯文本、可手改、可版本管理
- 串口下拉自动枚举本机可用端口，配置中已拔掉的端口不会导致绑定异常

### 实时监控
- 多设备并发轮询，每台设备一个独立采集任务，互不阻塞
- 实时数值表格 + 多曲线趋势图（ScottPlot 5），自动量程，十字准线读数
- 采集异常按点位独立降级：某个点位读失败不影响同设备其它点位
- 断线自动重连：连接失败或链路中断后按扫描周期自动重试，恢复后继续采集
- 点位“启用”开关真实生效：关闭的点位不参与采集与显示
- 内存环形缓冲，历史数据与曲线均受 36000 点上限约束，长时间运行不爆内存

### 历史报表
- 按原始采集时间逐样本展示历史明细，附统计表（成功/失败次数、最大 / 最小 / 平均等）
- 一键导出 Excel（ClosedXML），主数据与统计分两个 Sheet
- 支持停止采集时自动导出到指定目录

### 界面
- 卡片式布局、圆角控件、斑马纹表格，全 Dock/Anchor 自适应
- 三套皮肤一键切换：**浅色 / 深色 / 工业绿**，选择结果记忆在 `ui.skin`
- 深色皮肤含系统级深色标题栏（DWM）

## 技术栈

| 用途 | 选型 |
|---|---|
| 运行时 | .NET 10（`net10.0-windows`）/ WinForms |
| Modbus 通信 | NModbus4 2.1.0 |
| 串口 | System.IO.Ports |
| 图表 | ScottPlot.WinForms 5.1.59 |
| Excel 导出 | ClosedXML 0.105.1 |
| 序列化 | System.Text.Json |

## 环境要求

- Windows 10 / 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)（仅运行可只装 .NET 10 Desktop Runtime）
- 采集 RTU 设备需要本机串口（或 USB 转串口）驱动

## 快速开始

```bash
git clone https://github.com/Icemoon1115/ModbusAcquisitionSystem.git
cd ModbusAcquisitionSystem

# 运行
dotnet run

# 或发布（输出到 bin/Release/net10.0-windows/win-x64/）
dotnet publish -c Release
```

打包 Release 用的两个 zip（独立版 + 框架依赖版，输出到 `dist/`，版本号默认读取 csproj）：

```powershell
powershell -ExecutionPolicy Bypass -File scripts/build-release.ps1
```

首次运行没有 `config.json` 时程序以空配置启动，先在「设备管理」页添加设备，再在「点位配置」页挂点位，保存后即可开始采集。

也可以直接复制示例配置改名使用：

```bash
copy config.example.json config.json
```

## 配置文件说明

`config.json` 是一个 `DeviceConfig` 数组，结构与 `config.example.json` 一致：

```jsonc
[
  {
    "Name": "1号温控表",          // 设备名（实时行、报表里的前缀）
    "ConnectionType": "RTU",     // RTU / RS485 / RS422（都是串口，协议同 Modbus RTU）/ TCP 以太网
    "PortName": "COM3",          // RTU：串口名
    "BaudRate": 9600,            // RTU：波特率（8-N-1 固定）
    "IpAddress": "192.168.1.10", // TCP：客户端=设备 IP；服务器=监听地址（0.0.0.0 表示全部）
    "TcpPort": 502,              // TCP：客户端=设备端口；服务器=监听端口
    "TcpMode": "客户端",          // TCP：客户端（连设备）/ 服务器（设备连入）
    "SlaveId": 1,                // 从站地址
    "ScanIntervalMs": 1000,      // 轮询周期（毫秒）
    "Tags": [
      {
        "Name": "温度",
        "Address": 0,            // 寄存器起始地址（0 基）
        "FunctionCode": "03",    // 功能码：03 读保持寄存器 / 04 读输入寄存器
        "DataType": "Float32",   // Int16 / UInt16 / Int32 / Float32（Int32=Long、Float32 均占 2 个寄存器）
        "WordOrder": "CDAB",     // 32 位类型（Int32/Float32）字序：ABCD / CDAB
        "Scale": 1.0,            // 工程量系数：值 = 原始值 * Scale + Offset
        "Offset": 0.0,
        "Unit": "℃",
        "Decimals": 2,
        "Enabled": true
      }
    ]
  }
]
```

## 目录结构

```
├─ Forms/          主窗体（Designer 分离）
├─ Models/         设备、点位、实时行、历史记录模型
├─ Services/       配置读写、Modbus 连接、数据解析、轮询引擎
├─ UI/             主题令牌、皮肤、自绘控件（圆角按钮 / 导航 / 卡片 / 换肤器）
├─ docs/screenshots/ 界面截图
├─ scripts/        打包脚本与包内说明（build-release.ps1）
├─ Program.cs      入口
├─ config.example.json
└─ ModbusAcquisitionSystem.slnx
```

## 界面定制

所有颜色与字体集中在 `UI/Theme.cs`，三套皮肤的色值在 `UI/Skin.cs` 的 `SkinPalette` 中定义。
新增颜色请先加令牌并同步三套调色板，不要在窗体里写死颜色，否则换肤后不跟随。

## 已知限制

- RTU 帧格式固定 8-N-1（数据位/校验位/停止位不可调），波特率可在设备表中配置
- 表格滚动条与下拉编辑框的原生部分仍由系统绘制，深色皮肤下颜色不完全统一
- 无鉴权与多用户体系，定位是单机工具

## 贡献

欢迎提 Issue 和 PR：fork → 建分支 → 提交 → 开 Pull Request。改动通信与解析逻辑时请附带对应设备的寄存器表或抓包说明。

## 许可证

[MIT](LICENSE) —— 可自由使用、修改、分发，包括商业用途，保留版权声明即可。
