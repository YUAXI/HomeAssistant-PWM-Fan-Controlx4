# FanControl.ESPHome

[English](./README.md) · **简体中文**

[下载插件](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) · [Wiki 中文](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl)

在 Windows [FanControl](https://github.com/Rem0o/FanControl.Releases) 中直接控制 ESP32 PWM x4。每台板子提供四个控制通道及配对的转速，可选温度 A–D。适用于本仓库 v2.0 中英文固件，使用 FanControl V291 的 .NET 10 插件接口构建。电脑须能直接访问设备的 ESPHome 网页。

## 安装与使用

1. 从托盘退出 FanControl。将 `FanControl.ESPHome.dll` 放入 FanControl 安装目录的 `Plugins` 文件夹。保留软件自带的 `FanControl.Plugins.dll`。
2. 将 `FanControl.ESPHome.example.json` 复制到安装目录的 `Configurations` 文件夹，改名为 `FanControl.ESPHome.json`。已有配置时直接编辑，保留 `userConfig.json`。
3. 按下表填写配置，重新启动 FanControl。在“设置 → 插件”确认出现 **ESPHome PWM x4**。若首页尚未显示通道，可刷新传感器。查看转速无需启动校准。自动校准会改变转速，并可能停转风扇。
4. 先检查风扇编号，在指定通道开启手动控制或关联曲线。可用 CPU 或 GPU 温度作为曲线来源。0% 会切断风扇供电，正数四舍五入到 1–100 档。转速由板子约每 4 秒刷新，温度约每 5 秒刷新。未接的探头显示为不可用。
5. 停用该路控制后检查原温度绑定是否恢复。卸载时先停用所有 ESP32 通道，等板子恢复原设置，再从托盘退出并移除插件 DLL。

| 配置项 | 填写方式 |
| --- | --- |
| `Devices` | 每块板一个对象。同一板只填一次，建议在路由器上固定 IP |
| `Name` | 显示名称前缀，例如“机柜” |
| `Host` / `Port` | 设备的 IP 或主机名，不加协议和路径。端口默认 80 |
| `Language` | 固件的实体语言，中文 `zh` 或英文 `en`，与 Windows 界面语言无关 |
| `TemperatureSensors` | DS18B20 或雷达版设为 `true`，Basic 设为 `false` |
| `ManageBindings` | 设为 `true` 允许插件按通道接管本地温控。省略或设为 `false` 时只允许控制 Basic 或已手动解绑的通道 |

## 控制权与断线

- 插件订阅 `/events`，仅在 FanControl 下发调速指令后接管对应通道。接管时记录开关、档位和已绑定温度源，切到“未绑定”并读回确认。正常停用或退出时尝试恢复原来的输出和温度源。若用户另选了温度源，插件会让出控制。请勿同时用 HA 自动化调节同一路。
- **现有固件会保存“未绑定”。** 电脑崩溃、强制结束程序或断网时，设备可能保持最后的输出，甚至持续停转。插件会在运行期间重连，但没有板端心跳保护。异常退出后请在设备网页检查每路开关和 F1-Src 至 F4-Src，手动恢复所需温度源。关键散热请保留独立保护。
- 如果没有 HA 或其他 ESPHome 原生 API 客户端长期在线，现有固件可能每 15 分钟重启。仅使用 HTTP 时可在固件现有的 `api:` 下增加 `reboot_timeout: 0s`，保留加密配置，重新编译刷写。参见 [ESPHome Native API](https://esphome.io/components/api/)。
- 插件使用未认证 HTTP。只在可信局域网使用，勿将设备暴露到公网。通道无数据时检查 IP、语言、设备网页和 FanControl 日志。端口和地址变化会改变通道标识，需检查曲线配对。

## 编译与测试

需要 .NET 10 SDK 和已解压或安装的 FanControl。在仓库根目录的 PowerShell 中运行下方命令，将路径换成含有 `FanControl.Plugins.dll` 的目录。构建脚本会先运行模拟测试，再输出 `dist/FanControl.ESPHome.zip`，不会操作实机。

```powershell
./fancontrol/build.ps1 -FanControlDir 'C:\FanControl'
```

构建后可用以下命令对中文版 DS18B20 主板做只读诊断，请将示例 IP 换成设备地址。

```powershell
dotnet ./fancontrol/tests/bin/Release/net10.0/Tests.dll --read 192.0.2.1
```

诊断程序只在测试输出目录中写入自己的测试配置。另一个选项 `--test-first-fan` 会让风扇 1 以 50% 转速运行约 9 秒，仅限有人看护且风扇 1 初始停转的测试环境。
