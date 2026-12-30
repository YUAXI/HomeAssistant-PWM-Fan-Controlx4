<h1 align="center">ESP32 PWM Fan Controller ×4</h1>

<p align="center">
  <strong>四路独立调速</strong> · 断电停转 · 本地温控
</p>

<p align="center">
  <a href="https://esphome.io/"><img src="./docs/images/platforms/esphome.svg" alt="ESPHome"/></a>
  <a href="https://www.home-assistant.io/"><img src="./docs/images/platforms/home-assistant.svg" alt="Home Assistant"/></a>
  <a href="https://getfancontrol.com/"><img src="./docs/images/platforms/fancontrol.svg" alt="FanControl"/></a>
</p>

<p align="center"><a href="./README.md">English</a> · <strong>简体中文</strong></p>

<p align="center">
  <a href="#快速上手">快速上手</a> ·
  <a href="#固件选择与下载">固件</a> ·
  <a href="./docs/wiki/zh/FanControl.md">FanControl</a> ·
  <a href="#硬件资料">硬件</a> ·
  <a href="https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki">Wiki</a>
</p>

这款基于 ESPHome 的控制器可独立控制最多四把 12 V PWM 风扇，适用于 NAS、服务器和网络机柜。你可以在浏览器中调速，也可以让风扇跟随电脑的 CPU、GPU 温度或机柜内的探头读数自动调速。

<p align="center">
  <img src="./docs/images/hardware/interface-map-zh.webp" width="760" alt="控制板接口图，标出 FAN1–FAN4、12 V 电源、USB-C、温度探头和扩展接口"/>
</p>

## 核心特性

- **四路独立控制**　每路支持 1%–100% PWM 调速和转速反馈（RPM）。关闭某一路时，控制板会切断该路供电。
- **本地温控**　温控版和雷达版最多接入 4 个 DS18B20 探头。每路可单独选择探头、设定温度范围和风速上下限，无需 Home Assistant 在线。
- **无线管理**　所有 v2.0 固件都支持 Wi-Fi 配网、网页控制、OTA 升级和蓝牙代理。

## 支持平台与控制方式

| 平台与指南 | 用途 |
|---|---|
| [Web 控制面板](#快速上手) | 用浏览器调速、查看转速，无需安装软件 |
| [FanControl](./docs/wiki/zh/FanControl.md) | 在 Windows 上按 CPU 或 GPU 温度调速 · [下载插件 ZIP](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) |
| [Home Assistant](./docs/wiki/zh/Home-Assistant.md) | 添加 ESPHome 设备，设置智能家居自动化 |
| [HTTP REST API](./docs/wiki/zh/HTTP-API.md) | 用 Python 等脚本读取转速、控制风扇 |
| [ESPHome](./docs/wiki/zh/Firmware.md) | 自定义 YAML 配置并编译固件 |

> **使用 FanControl 时**，请避免让多个程序同时控制同一路。电脑崩溃或断网后，风扇可能保持最后的输出，包括停转。请在设备网页核对转速和温度绑定，详见[断线与异常恢复](./docs/wiki/zh/FanControl.md#断线与异常恢复)。

<details open>
<summary>查看 Home Assistant 设备页和仪表板</summary>

[![Home Assistant 风扇控制与转速反馈](./docs/images/screenshots/ha-device-zh.png)](./docs/images/screenshots/ha-device-zh.png)
[![Home Assistant 中的 NAS 散热监控仪表板](./docs/images/screenshots/ha-dashboard-zh.png)](./docs/images/screenshots/ha-dashboard-zh.png)

</details>

## 快速上手

**已预装固件的成品可直接配网。** 空白板或需要更换功能版本的设备，请先[选择固件](#固件选择与下载)。

1. **接线供电。** 断电时将 4 针 PWM 风扇接到 FAN1–FAN4，再接入 12 V 直流电源（建议至少 2 A，并按风扇总电流留出余量）。USB-C 仅用于刷写和调试。
2. **配置 Wi-Fi。** 用手机或电脑连接热点 `ESP32-Fan-22810`，打开 `http://192.168.4.1`，选择家里的 Wi-Fi 并输入密码。
3. **打开设备网页。** 控制板重启后，回到同一局域网，从路由器的设备列表查找控制板 IP，在浏览器打开 `http://设备IP`。
4. **测试一路风扇。** 温控版或雷达版先把该路温度源设为「未绑定」。打开风扇，调到 50%，确认转速有读数。需要自动温控时，再选回对应的探头。

原版固件的网页和 HTTP API 无需密码，请仅在可信局域网内使用。

[完整配网与刷写教程](./docs/wiki/zh/Getting-Started.md) · [风扇不转或设备连不上？](./docs/wiki/zh/Troubleshooting.md)

## 固件选择与下载

**先确认硬件版本。** 当前发布包适用于 **v2.0 双核板**。v1.0 板和单核板请使用[对应的归档配置](./firmware/zh/archive/)自行编译。单核板无法启动双核固件。

| 按需求选择固件 | 中文版文件名前缀 |
|---|---|
| **Basic** · 通过网页、Home Assistant 或 FanControl 调速 | `v2.0-basic-zh` |
| **DS18B20** · 在基础版上增加本地探头控温 | `v2.0-ds18b20-zh` |
| **DS18B20 + 雷达** · 在温控版上增加人体存在检测 | `v2.0-ds18b20-radar-zh` |

三种固件都提供英文版（`-en`）和中文版（`-zh`）。功能相同，实体名称和 HTTP API 路径随语言变化。使用 FanControl 时，请让插件的 `Language` 与固件一致。

**[前往 GitHub Releases 下载固件](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)** · [首次刷写](./docs/wiki/zh/Getting-Started.md#23-刷写固件) · [升级与回滚](./docs/wiki/zh/Firmware.md#升级与回滚)

## 扩展功能

### DS18B20 本地温控

默认设置下，温度不超过 30 °C 时风扇断电，40 °C 时输出 50% PWM，达到 50 °C 后全速运行。探头读数异常时，控制板保持当前输出。

<p align="center">
  <img src="./docs/images/diagrams/temperature-curve-zh.png" width="640" alt="默认温控曲线，30 °C 至 50 °C 之间 PWM 输出从 0% 线性增加到 100%"/>
</p>

不同风扇的启动占空比有差异。请实测能让风扇稳定启动的最低值，再设置 `F-Min`。[查看探头接线与调参示例](./docs/wiki/zh/Temperature-Control.md)

### LD2402G 毫米波雷达

雷达版可向 Home Assistant 上报人体存在状态和目标距离，用于设置有人靠近时降低风扇噪声等自动化。[查看雷达接线与联动示例](./docs/wiki/zh/Radar.md)

## 硬件资料

| v2.0 资料 | 文件 |
|---|---|
| PCB 与元件 | [立创 EDA 工程](./hardware/v2.0/pcb/pwmx4-pcb-v2.0-easyeda.epro2) · [Gerber](./hardware/v2.0/pcb/pwmx4-pcb-v2.0-gerber.zip) · [BOM](./hardware/v2.0/pcb/pwmx4-pcb-v2.0-bom.xlsx) · [PCB STEP](./hardware/v2.0/pcb/pwmx4-pcb-v2.0.step) |
| 外壳 v2.0 | [打印文件与试装说明](./hardware/v2.0/enclosure/print-files/README.zh.md) · [SolidWorks 工程](./hardware/v2.0/enclosure/solidworks/) · [STEP](./hardware/v2.0/enclosure/step/) · [装配图与视频](./hardware/v2.0/enclosure/assembly-guide/) |
| 外壳图示与归档 | [装配分解图](./docs/images/hardware/enclosure-v2.0-exploded.png) · [v1.0 硬件归档](./hardware/archive/v1.0/) |
| 接线与版本 | [引脚分配与供电](./docs/wiki/zh/Hardware.md) · [各版本硬件索引](./hardware/README.zh.md) |

## 文档与开发

- **使用帮助**　[Wiki 首页](./docs/wiki/zh/Home.md) · [常见问题](./docs/wiki/zh/FAQ.md) · [故障排查](./docs/wiki/zh/Troubleshooting.md) · [实体与参数](./docs/wiki/zh/Entities.md)
- **源码与构建**　[ESPHome 配置](./firmware/README.zh.md) · [FanControl 插件与测试](./fancontrol/README.zh.md) · [开发指南](./docs/wiki/zh/Development.md)
- **图片索引**　[产品介绍、硬件图示与界面截图](./docs/images/README.zh.md)
- **版本记录**　[更新日志](./docs/wiki/zh/Changelog.md) · [发布版本](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)

## 许可证

- **硬件与文档**　[硬件设计](./hardware/LICENSE)、[文档](./docs/LICENSE)及两份 README 采用 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode)。非商业分享时请署名 YUAXI (CoolMaker Lab)，保留许可声明、附上协议链接并注明改动，衍生作品须以相同方式共享。商业授权请联系 [yuaxi0806@gmail.com](mailto:yuaxi0806@gmail.com)。
- **固件与软件**　[固件](./firmware/LICENSE)、[FanControl 插件](./fancontrol/LICENSE)、[脚本](./scripts/LICENSE)、[构建工作流](./.github/workflows/LICENSE)及根目录的 Git 配置文件采用 MIT 许可证，允许商用。分发副本或实质性部分时须保留版权和许可声明。

[拆分授权](./LICENSE)前已按 MIT 发布的版本仍沿用原 MIT 条款。

<details>
<summary>GitHub Star 增长趋势</summary>

<a href="https://www.star-history.com/#YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;Date">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date&amp;theme=dark">
    <img src="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date" alt="GitHub Star 累计数量随时间的变化">
  </picture>
</a>

</details>
