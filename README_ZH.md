# HomeAssistant-PWM-Fan-Controlx4

<p align="center"><a href="readme.md">English</a> · <a href="README_ZH.md">中文</a></p>

一个基于 ESPHome 的 4 路 PWM 风扇控制器，支持 Home Assistant、Web 控制面板和 HTTP REST API。每路风扇都可以独立开关、调速和读取转速；v2.0 固件还支持 DS18B20 温度控制及 LD2402G 毫米波雷达扩展。

<p align="center">
  <a href="./docs/images/product/zh/product-overview.png"><img src="./docs/images/product/zh/product-overview.png" width="32%" alt="四路 PWM 风扇控制器"/></a>
  <a href="./docs/images/product/zh/home-assistant.png"><img src="./docs/images/product/zh/home-assistant.png" width="32%" alt="Home Assistant 独立开关与转速监测"/></a>
  <a href="./docs/images/product/zh/custom-firmware.png"><img src="./docs/images/product/zh/custom-firmware.png" width="32%" alt="自定义温控曲线与扩展接口"/></a>
</p>

<p align="center">
  <img src="./docs/images/hardware/interface-map-zh.webp" width="900" alt="ESP32 4 路 PWM 风扇控制器接口分布图"/>
</p>

<p align="center"><em>接口分布：ESP32 主控、Type-C 固件刷写/调试口、12V DC 供电座、4Pin 自定义扩展排针、4 路风扇接口（FAN1–FAN4）以及 3Pin 温度传感器接线端子。</em></p>

## 文档与 Wiki

**Windows 版 FanControl** · [下载插件 ZIP](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) · [安装指南](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl) · [源码与测试](./fancontrol/)

除本 README 外，项目还提供一套完整的中英双语 Wiki：

| 主题 | 中文 | English |
|:-----|:-----|:--------|
| 首页 / 导航 | [中文首页](./docs/wiki/zh/Home.md) | [Wiki home](./docs/wiki/en/Home-EN.md) |
| 快速上手 | [快速上手](./docs/wiki/zh/Getting-Started.md) | [Getting started](./docs/wiki/en/Getting-Started-EN.md) |
| 固件版本与编译 | [固件版本](./docs/wiki/zh/Firmware.md) | [Firmware](./docs/wiki/en/Firmware-EN.md) |
| 实体清单与参数 | [实体参考](./docs/wiki/zh/Entities.md) | [Entities](./docs/wiki/en/Entities-EN.md) |
| 温度控制 | [温度控制](./docs/wiki/zh/Temperature-Control.md) | [Temperature control](./docs/wiki/en/Temperature-Control-EN.md) |
| 毫米波雷达 | [毫米波雷达](./docs/wiki/zh/Radar.md) | [mmWave radar](./docs/wiki/en/Radar-EN.md) |
| HTTP API | [HTTP API](./docs/wiki/zh/HTTP-API.md) | [HTTP API](./docs/wiki/en/HTTP-API-EN.md) |
| Windows 风扇控制 | [FanControl 接入](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl) | [FanControl setup](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl-EN) |
| HA 集成与自动化 | [Home Assistant](./docs/wiki/zh/Home-Assistant.md) | [Home Assistant](./docs/wiki/en/Home-Assistant-EN.md) |
| 硬件资料 | [硬件资料](./docs/wiki/zh/Hardware.md) | [Hardware](./docs/wiki/en/Hardware-EN.md) |
| 故障排查 | [故障排查](./docs/wiki/zh/Troubleshooting.md) | [Troubleshooting](./docs/wiki/en/Troubleshooting-EN.md) |
| 常见问题 | [常见问题](./docs/wiki/zh/FAQ.md) | [FAQ](./docs/wiki/en/FAQ-EN.md) |
| 开发指南 | [开发指南](./docs/wiki/zh/Development.md) | [Development](./docs/wiki/en/Development-EN.md) |
| 更新记录 | [更新记录](./docs/wiki/zh/Changelog.md) | [Changelog](./docs/wiki/en/Changelog-EN.md) |

> Wiki 源文件位于 [`docs/wiki/`](./docs/wiki/)，可一键发布为 GitHub Wiki，发布与维护方法见 [docs/wiki/README.md](./docs/wiki/README.md)。

## 1. 固件版本与下载

### 1.1 先确认硬件版本

**2026-11-12 之后售卖的成品全部为双核版本**，因此当前固件为双核 v2.0。整个 v1.0 系列（双核与单核）以及该日期之前出货的 `v2.0 单核` 变体都已归档到 [`firmware/*/archive/`](./firmware/zh/archive/)，仅用于更早的硬件。

> 单核设备无法启动双核固件——老款单核控制器的用户必须刷对应的归档单核固件。反过来是安全的：双核设备也可以运行归档的单核固件，只是会闲置一个核心。v1.0 固件作为归档配置继续保留，供 v1.0 板卡使用。

### 1.2 固件选择

| 固件版本 | 处理器 | 主要功能 | 适用场景 |
|:---------|:------:|:---------|:---------|
| **v2.0 Basic** | 双核 | 基础 4 路风扇控制、转速显示、Web、HTTP API、诊断、BLE Proxy | v2.0 硬件，不使用本地温度和雷达 |
| **v2.0 DS18B20** | 双核 | v2.0 Basic 功能 + 最多 4 个 DS18B20 温度传感器 + 本地自动调速 | 服务器、机柜、NAS 等需要脱离 HA 独立控温的场景 |
| **v2.0 DS18B20+雷达** | 双核 | DS18B20 版本功能 + LD2402G 24GHz 毫米波人体存在检测 | 需要按人体存在状态联动的智能家居场景 |

> **v1.0 已全部归档。** v1.0 双核与 v1.0 单核配置分别位于 [`firmware/en/archive/v1.0/`](./firmware/en/archive/v1.0/) 和 [`firmware/zh/archive/v1.0/`](./firmware/zh/archive/v1.0/)，不再进入 CI 和 Release。

所有版本均支持：

- 4 路风扇独立 PWM 调速，速度范围为 1-100%，支持完全断电停转。
- 4 路风扇转速（RPM）读取。
- Home Assistant ESPHome 集成、Web 控制面板和 HTTP REST API。
- 运行时间、Wi-Fi 信号、IP 地址、SSID 和 ESPHome 版本等诊断实体。
- 蓝牙代理（BLE Proxy），用于扩展 Home Assistant 的蓝牙覆盖范围。

### 1.3 功能对比

| 功能 | v2.0 Basic | v2.0 DS18B20 | v2.0 + 雷达 |
|:-----|:----------:|:------------:|:-----------:|
| 4 路 PWM 风扇控制 | ✅ | ✅ | ✅ |
| 完全断电停转 | ✅ | ✅ | ✅ |
| 实时转速显示 | ✅ | ✅ | ✅ |
| Web 界面 / HTTP API | ✅ | ✅ | ✅ |
| Windows FanControl 插件 | ✅ | ✅ | ✅ |
| 诊断实体 | ✅ | ✅ | ✅ |
| 蓝牙代理 | ✅ | ✅ | ✅ |
| DS18B20 温度控制 | - | ✅ | ✅ |
| LD2402G 毫米波雷达 | - | - | ✅ |

归档的 v1.0 及单核构建功能与对应 v2.0 版本一致（v1.0 没有温度与雷达支持），仅 CPU 调度或版本代际不同。

### 1.4 下载预编译固件

固件由 GitHub Actions 自动编译并发布，无需手动打包：

[前往 GitHub Releases 下载](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)

每个版本包含以下 3 类文件：

| 文件后缀 | 用途 |
|:---------|:-----|
| `.firmware.bin` | 常规刷写使用的标准固件 |
| `.firmware.factory.bin` | 完整恢复出厂设置时使用的工厂固件 |
| `.firmware.ota.bin` | 已联网设备的 OTA 升级固件 |

Release 中的版本名称与配置文件对应关系如下（每个版本提供英文、中文两份固件，**英文版为首选**）：

| Release 名称 | 语言 | 配置文件 |
|:-------------|:-----|:---------|
| `v2.0-basic-en` | 英文 | `firmware/en/v2.0/dual-core/basic/config.yaml` |
| `v2.0-basic-zh` | 中文 | `firmware/zh/v2.0/dual-core/basic/config.yaml` |
| `v2.0-ds18b20-en` | 英文 | `firmware/en/v2.0/dual-core/ds18b20/config.yaml` |
| `v2.0-ds18b20-zh` | 中文 | `firmware/zh/v2.0/dual-core/ds18b20/config.yaml` |
| `v2.0-ds18b20-radar-en` | 英文 | `firmware/en/v2.0/dual-core/ds18b20-radar/config.yaml` |
| `v2.0-ds18b20-radar-zh` | 中文 | `firmware/zh/v2.0/dual-core/ds18b20-radar/config.yaml` |

> **v1.0 与所有单核构建均已归档**，不再作为 Release 产物发布；配置仍保留在 `firmware/en/archive/` 和 `firmware/zh/archive/`（`v1.0 双核/单核` 与 2026-11-12 之前的 `v2.0 单核` 变体），需要为老设备编译时可直接使用。

固件总目录（中英文、当前/归档版本对照与编译命令）见 [`firmware/README.md`](./firmware/README.md)。

### 1.5 自定义编译

需要修改 Wi-Fi、实体名称或其他 ESPHome 配置时，可以直接编辑上表中的 `config.yaml`，然后使用 ESPHome 编译和刷写。当前所有配置都使用 ESP32 DevKit、ESP-IDF 框架并启用双核；只有 `archive/` 下的单核构建设置 `CONFIG_FREERTOS_UNICORE: "y"`。

### 1.6 多台设备与设备命名

所有版本的固件都启用了 `name_add_mac_suffix: true`：

- **同一份固件可以直接刷到任意多台设备**，不需要为每台单独编译打包。
- 设备启动时会自动把自身 MAC 地址的最后 3 字节追加到名字后面：node name 形如 `esp32pwm22810-a1b2c3`，Home Assistant 中的设备名形如 `ESP32 PWM 22810 a1b2c3`。
- 实体 ID 同样带该后缀（形如 `fan.esp32_pwm_22810_a1b2c3_feng_shan_1`），同一网络下的多台控制器互不影响。
- mDNS 主机名（`<node name>.local`）与 OTA 目标地址也一并带上后缀。

> **为什么必须这样做**：Home Assistant 以固件中的 `name` 作为 ESPHome 设备的唯一标识。多台设备使用同一个 `name` 时，HA 会触发[名称冲突解决](https://www.home-assistant.io/integrations/esphome/#reconfiguration-and-device-replacement)：只提供「迁移」和「覆盖」两个选项，后添加的设备会直接覆盖已有设备，两台设备无法同时存在。

如果希望设备名更整齐（例如 `fanctrl-01`），也可以为每台设备单独编译一次，用替换变量命名：

```yaml
substitutions:
  device_name: fanctrl-01

esphome:
  name: ${device_name}
  name_add_mac_suffix: false
```

注意：开启后缀后 `name` 最长只能 24 个字符（ESPHome 主机名上限 31 个字符，后缀占 7 个字符），`esp32pwm22810` 远低于该限制。

## 2. 快速上手

### 2.1 供电

| 供电方式 | 接口 | 电压 | 说明 |
|:---------|:-----|:-----|:-----|
| **DC 接口（推荐）** | DC 座，5.5×2.5mm（5525） | 12V / 2A 以上 | 正常运行，同时为风扇和 ESP32 供电 |
| Type-C 接口 | USB-C | 5V | 仅用于刷写和调试，不能驱动风扇正常工作 |

### 2.2 首次配网

设备上电后会创建无密码 Wi-Fi 热点 `ESP32-Fan-22810`：

1. 使用手机或电脑连接 `ESP32-Fan-22810`。
2. 浏览器访问 `http://192.168.4.1`（推荐）。mDNS 主机名带 MAC 后缀，形如 `http://esp32pwm22810-xxxxxx.local`。
3. 在 Wi-Fi 配置向导中选择目标 Wi-Fi 并输入密码。
4. 设备连接成功后会自动重启。

如果需要跳过首次配网，可以在刷写前于配置文件中预设 `wifi.ssid` 和 `wifi.password`。

#### 用 BOOT 恢复出厂设置

刷入支持此功能的 v2.0 双核固件后，等设备正常启动，**长按 BOOT 至少 10 秒再松开**。设备会清除已保存的 Wi-Fi 凭据、风扇状态和本机控制参数，然后自动重启。使用默认固件时，连接 `ESP32-Fan-22810` 热点即可重新配网。

RES（RST）用于硬件复位。按住 BOOT 时按 RES 或重新上电会进入刷机下载模式。

### 2.3 刷写固件

使用 Type-C 连接设备和电脑，选择对应硬件的固件，使用 ESPHome 刷写工具或 `esptool` 完成首次刷写——多台设备都刷同一个 `.bin` 即可。设备联网后可以使用 `.firmware.ota.bin` 远程升级，OTA 目标填写该设备自身的 IP 或主机名。

### 2.4 接入 Home Assistant

先确保已安装 Home Assistant 的 ESPHome 集成：

1. 打开 **设置 → 设备与服务 → 添加集成**，搜索 **ESPHome**。
2. 选择自动发现的那台设备 `ESP32 PWM 22810 xxxxxx`（`xxxxxx` 为该设备的 MAC 后缀），或手动输入设备 IP 地址。
3. 输入以下配置文件中的 API 加密密钥并提交：

   ```text
   LqGIGJ3qyRc+6X6hsMe5vAms+Jyh2lOMh1FQu8yyuzk=
   ```

接入后通常会出现以下实体：

| 实体类型 | 数量 | 说明 |
|:---------|:----:|:-----|
| 风扇 | 4 个 | 独立开关和 1-100% 调速 |
| 转速传感器 | 4 个 | 单位为 RPM |
| 温度传感器 | 4 个 | 仅 v2.0 DS18B20 及雷达固件，名称为温度 A/B/C/D |
| 蓝牙代理 | 1 个 | BLE Proxy 节点 |
| 诊断实体 | 若干 | 运行时间、Wi-Fi 信号、IP、SSID、ESPHome 版本等 |

### 2.5 Web 控制面板

浏览器访问 `http://设备IP` 即可打开 Web 控制面板，不依赖 Home Assistant。面板可以查看 4 路风扇状态、独立调节风速并查看设备运行信息。

### 2.6 多台设备同时接入

每台设备的名字都带自己的 MAC 后缀，因此可以按同样步骤重复添加任意多台控制器：在 **设置 → 设备与服务** 中选中自动发现的那台 `ESP32 PWM 22810 xxxxxx`，输入同一个 API 加密密钥即可，多台设备会作为独立条目并存。

如果之前已经用重名固件接入过某台设备，请先删除那条旧条目（**设置 → 设备与服务 → ESPHome → 删除**），再重新添加。设备名后缀就是该设备 MAC 地址的最后 3 字节，可与路由器 DHCP 列表或设备页面核对，避免认错设备。

### 2.7 使用 Windows FanControl 调速

[FanControl](https://github.com/Rem0o/FanControl.Releases) 插件通过局域网独立控制四路风扇并回读对应转速。三款 v2.0 固件都能用 CPU 或 GPU 温度曲线调速，温控版和雷达版还可读取最多四个 DS18B20 探头。已在 FanControl V291（.NET 10）上测试。

1. 从托盘退出 FanControl。[下载并解压插件包](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip)，将 `FanControl.ESPHome.dll` 放入 FanControl 安装目录下的 `Plugins` 文件夹。
2. 将示例 JSON 复制为 `Configurations/FanControl.ESPHome.json`。`Host` 填控制板 IP，`Language` 按固件语言填 `zh` 或 `en`。Basic 版还需将 `TemperatureSensors` 改为 `false`。
3. 重启后在 **设置 → 插件** 确认出现 **ESPHome PWM x4**，再给目标通道分配曲线。设为 0% 会切断风扇供电。

示例配置允许插件接管时自动解除该路温度绑定。电脑崩溃或断网后，该路可能保持未绑定状态和最后的输出。启用前请阅读 [控制权切换与异常恢复](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl)。

## 3. v2.0 温度与雷达功能

### 3.1 DS18B20 接线

DS18B20 接入 v2.0 板载 **GPIO14** 的 3PIN 排针，使用 1-Wire 总线：

| DS18B20 引脚 | 连接位置 |
|:------------:|:---------|
| VCC | 3.3V 或 5V |
| GND | GND |
| DATA | GPIO14 |

配置已集成上拉电阻，GPIO14 总线最多可并联 4 个 DS18B20。固件按总线索引将其命名为 **温度 A、温度 B、温度 C、温度 D**。

### 3.2 本地温度调速

本节适用于 `v2.0-ds18b20` 和 `v2.0-ds18b20-radar` 固件。接入设备后，在 Home Assistant 的 **ESP32 PWM 22810 xxxxxx** 设备页面中，为每路风扇设置温度源和参数：

| 参数 | 作用 | 默认值 |
|:-----|:-----|:------:|
| 温度源绑定 `F-Src` | 选择未绑定或温度 A/B/C/D | 风扇 1-4 分别绑定 A-D |
| 启控温度 `T-Min` | 温度低于或等于该值时断电停转 | 30°C |
| 满载温度 `T-Max` | 温度高于或等于该值时使用最高风速 | 50°C |
| 最低风速 `F-Min` | 线性调速区间的最低风速 | 0% |
| 最高风速 `F-Max` | 线性调速区间的最高风速 | 100% |

控制逻辑：

```text
温度 ≤ T-Min                   → 断电完全关停风扇
T-Min < 温度 < T-Max           → 按温度线性比例调速
温度 ≥ T-Max                   → 以 F-Max 运行
温度读取异常                    → 保持当前风速和运行状态
```

上述参数支持掉电保持。未绑定温度源的风扇不会执行本地温控逻辑，仍可通过 Home Assistant、Web 或 HTTP API 手动控制。

### 3.3 LD2402G 雷达接口

仅 `v2.0-ds18b20-radar` 固件启用雷达串口：

| 雷达接口 | 控制器接口 |
|:---------|:-----------|
| TX | GPIO4（UART RX） |
| RX | GPIO5（UART TX） |
| 电源 / 地 | v2.0 开发者排针的 5V / GND |

串口速率为 `115200`。雷达固件提供目标存在状态和目标距离实体，并提供最近、最远距离过滤参数，默认范围为 `0.10-1.5 m`。雷达与风扇、温度控制的联动关系可在 Home Assistant 中通过自动化配置。

## 4. Home Assistant 自动化控温

v2.0 DS18B20 固件已经支持本地温控；以下方式适用于所有版本，尤其适合 v2.0 Basic、已归档的 v1.0 构建，或需要使用 CPU 温度、环境温度等 Home Assistant 外部温度源的场景。

### 4.1 配置步骤

1. 打开 Home Assistant → **自动化与场景 → 创建自动化**。
2. 点击右上角 **更多 → YAML 编辑**。
3. 粘贴下方模板。
4. 将温度传感器和风扇实体 ID 替换为自己的实体后保存。

### 4.2 YAML 模板

```yaml
alias: "通用智能风扇线性调速"
description: "根据温度传感器数值线性控制风扇 PWM 占空比"
mode: restart

trigger:
  - platform: state
    entity_id: sensor.nas_temperature_x86_pkg_temp  # 需要修改

condition:
  - condition: template
    value_template: "{{ is_number(states('sensor.nas_temperature_x86_pkg_temp')) }}"  # 需要修改

action:
  - service: fan.set_percentage
    target:
      entity_id: fan.fan_1  # 需要修改
    data:
      percentage: >
        {% set current_temp = states('sensor.nas_temperature_x86_pkg_temp') | float(0) %}  {# 需要修改 #}
        {% set t_min = 30 %}
        {% set t_max = 50 %}
        {% set f_min = 0 %}
        {% set f_max = 100 %}
        {% if current_temp <= t_min %}
          {{ f_min }}
        {% elif current_temp >= t_max %}
          {{ f_max }}
        {% else %}
          {% set result = ((current_temp - t_min) * (f_max - f_min) / (t_max - t_min) + f_min) %}
          {{ result | round(0) | int }}
        {% endif %}
```

![温度与风速关系](./docs/images/diagrams/speed-chart-zh.png)

常见温度源示例：

| 温度来源 | 获取方式 | 示例实体 ID |
|:---------|:---------|:------------|
| 电脑 / 服务器 CPU | Glances 集成 | `sensor.nas_temperature_x86_pkg_temp` |
| 温湿度传感器 | Zigbee2MQTT / ZHA | `sensor.temperature_humidity_sensor_temperature` |
| 空调 / 暖气 | 智能空调集成 | `climate.living_air_conditioner` |
| 群晖 NAS | Synology DSM 集成 | `sensor.synology_disk_1_temperature` |
| 其他 ESPHome 设备 | ESPHome 集成 | 按实际设备填写 |

## 5. HTTP REST API

项目内置 Web Server，可以通过局域网 HTTP 请求控制风扇或读取传感器。控制命令使用 **POST**，状态读取使用 **GET**。中文版固件的实体名称包含中文，URL 必须进行 UTF-8 编码；英文版固件（`firmware/en/`，主推）使用 `Fan 1`、`Fan 1 RPM`、`Temp A` 等 ASCII 名称，路径只需把空格编码为 `%20`。

### 5.1 实体与路径示例

ESPHome 会根据配置中的 `name` 自动生成实体 ID。以下为第 1 路风扇示例（中文版固件）：

| 实体名称 | entity_id | URL 路径 |
|:---------|:----------|:---------|
| 风扇 1 | `fan.风扇_1` | `/fan/%E9%A3%8E%E6%89%87%201` |
| 风扇 1 转速 | `sensor.风扇_1_转速` | `/sensor/%E9%A3%8E%E6%89%87%201%20%E8%BD%AC%E9%80%9F` |

如需调用其他风扇，请按配置中的实体名称替换路径。也可以优先使用 Home Assistant 的 `fan.set_percentage` 服务，避免手动处理中文 URL。英文版固件的对应路径为 `/fan/Fan%201`、`/sensor/Fan%201%20RPM`。

### 5.2 Python 示例

```python
import requests
from urllib.parse import quote

base = "http://10.0.20.83"  # 替换为设备 IP

# 开启 2 号风扇并设置为 50%
requests.post(f"{base}/fan/{quote('风扇 2')}/turn_on", params={"speed_level": 50})

# 关闭 2 号风扇
requests.post(f"{base}/fan/{quote('风扇 2')}/turn_off")

# 读取 1 号风扇转速
response = requests.get(f"{base}/sensor/{quote('风扇 1 转速')}")
if response.status_code == 200:
    print("当前转速:", response.json()["value"])
```

## 6. 硬件资料与接口

### 6.1 硬件文件

v2.0 为推荐硬件版本：

| 类型 | v2.0 文件 | v1.0 文件 |
|:-----|:----------|:----------|
| PCB Gerber | [gerber.zip](./hardware/v2.0/pcb/gerber.zip) | [gerber.zip](./hardware/v1.0/pcb/gerber.zip) |
| BOM 清单 | [bom.xlsx](./hardware/v2.0/pcb/bom.xlsx) | [bom.xlsx](./hardware/v1.0/pcb/bom.xlsx) |
| 立创 EDA 工程 | [project.epro2](./hardware/v2.0/pcb/project.epro2) | [project.epro2](./hardware/v1.0/pcb/project.epro2) |
| 外壳主体 | [case.STEP](./hardware/v2.0/3d-models/print/case.STEP) | [case.step](./hardware/v1.0/3d-models/print/case.step) |
| 上盖 | [top-cover.STEP](./hardware/v2.0/3d-models/print/top-cover.STEP) | [top-cover.step](./hardware/v1.0/3d-models/print/top-cover.step) |

### 6.2 风扇接口映射

| 风扇 | PWM 输出 | Tach 转速输入 | 电源管理 |
|:----:|:--------:|:-------------:|:--------:|
| Fan1 | GPIO16 | GPIO32 | GPIO21 |
| Fan2 | GPIO17 | GPIO33 | GPIO22 |
| Fan3 | GPIO18 | GPIO25 | GPIO23 |
| Fan4 | GPIO19 | GPIO26 | GPIO13 |

v2.0 额外接口：

| 接口 | 说明 |
|:-----|:-----|
| GPIO14（3PIN 排针） | DS18B20 1-Wire 温度总线 |
| 4PIN 开发者排针（5V / GND / GPIO5 / GPIO4） | 可扩展 LD2402G 雷达、RS485 等外设 |

### 6.3 硬件设计要点

- **风扇电源控制**：使用 `TPS22810DBVR` 直接切断风扇供电，实现真正的完全停转。
- **电源方案**：12V → 5V（`TPS5430DDAR` DC-DC）→ 3.3V（`AMS1117-3.3`）。
- **USB 转串口**：板载 `CH340C`，通过 Type-C 连接电脑刷写和调试。

## 7. 更新记录

| 日期 | 更新内容 |
|:-----|:---------|
| 2026-12-27 | 发布 [Windows FanControl 插件](./fancontrol/)，支持四路 PWM 独立控制、转速回读和 DS18B20 温度读取。 |
| 2026-12-06 | v2.0 双核固件新增恢复出厂设置功能。设备正常启动后，长按 BOOT 至少 10 秒再松开，即可清除已保存的 Wi-Fi 凭据、风扇状态和本机控制参数，并自动重启。 |

<details>
<summary>查看历史更新</summary>

| 日期 | 更新内容 |
|:-----|:---------|
| 2026-11-15 | **整个 v1.0 系列**（双核与单核）归档到 `firmware/*/archive/v1.0/`；Release 只保留 v2.0 双核固件（3 个版本 × 2 种语言 = 6 个产物）。 |
| 2026-11-14 | v2.0 固件改为**双核构建**（2026-11-12 之后售卖的成品全部为双核）；单核构建移至 `firmware/*/archive/`，不再作为 Release 产物发布。 |
| 2026-11-14 | 英文优先发布：新增各版本纯英文固件（`firmware/en/`），中文固件移至 `firmware/zh/`；仓库首选语言改为英文（`readme.md`），中文版更名为 `README_ZH.md`。 |
| 2026-11-09 | 新增中英双语 Wiki 文档（`docs/wiki/`）：快速上手、固件版本、实体参考、温度控制、毫米波雷达、HTTP API、HA 自动化、硬件资料、故障排查、FAQ、开发指南与更新记录。 |
| 2026-10-14 | 固件启用 `name_add_mac_suffix`：同一份固件可刷多台设备，在 HA 中分别接入而不再互相覆盖。 |
| 2026-08-16 | 自动调速时温度低于或等于 `T-Min` 时断电停转，温度恢复后自动重启风扇。 |
| 2026-07-10 | DS18B20 读取异常时保持当前风速，移除异常时强制全速保护。 |
| 2026-07-01 | 全版本增加蓝牙代理；CI 自动编译并发布 Release；移除仓库中的预编译固件。 |
| v2.0 | 增加 DS18B20 温度控制、毫米波雷达固件和 v2.0 硬件设计。 |
| v1.0 | 提供 Web 界面、HTTP REST API 和诊断实体。 |

</details>

## 8. 许可证

我们希望通过这次调整支持个人玩家自由 DIY，同时避免有人在未署名或未经授权的情况下，直接使用硬件图纸和外壳设计量产转售。

- **硬件与文档** — [硬件设计](./hardware/LICENSE)、[文档](./docs/LICENSE)和根目录的两份 README 采用 [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode)（署名-非商业性使用-相同方式共享 4.0 国际）。欢迎个人 DIY 和非商业性修改与分享。分享时请保留 YUAXI (CoolMaker Lab) 署名，附上协议链接并注明改动，修改版须以相同方式共享。未经另行授权，不得商用。
- **固件与软件** — [固件](./firmware/LICENSE)、[FanControl 插件](./fancontrol/LICENSE)、[脚本](./scripts/LICENSE)、[构建工作流](./.github/workflows/LICENSE)及根目录的 Git 配置文件采用 MIT License，允许商用。分发软件副本或其实质性部分时，须保留版权声明和许可声明。

在引入[拆分授权](./LICENSE)的提交之前，已按 MIT 发布的旧版本仍沿用原 MIT 条款。自该提交起，新版本及后续更新适用上述拆分协议。

如需硬件商业授权，请联系 [yuaxi0806@gmail.com](mailto:yuaxi0806@gmail.com)。

## 9. GitHub Star 增长趋势

<a href="https://www.star-history.com/#YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;Date">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date&amp;theme=dark">
    <img src="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date" alt="GitHub Star 累计数量随时间的变化">
  </picture>
</a>
