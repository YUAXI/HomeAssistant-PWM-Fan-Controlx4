# 固件选择与下载

[← 首页](Home) · **中文** · [English](Firmware-EN)

[打开 Releases 下载](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases) · [首次 USB 刷写](Getting-Started#23-刷写固件) · [升级与回滚](#升级与回滚)

## 怎么判断该刷哪个

如果成品已预装所需功能，直接[首次配网](Getting-Started#22-首次配网)即可。

**先确认硬件。** 当前发布包适用于 v2.0 双核板。2026-11-12 之后售出的成品采用这一配置。更早的设备请先核对板卡版本和核心数。[v1.0 和单核设备使用归档构建](#归档的构建)。

## 版本矩阵

三个版本都支持四路独立供电与 PWM 调速、转速反馈、网页控制、Home Assistant、[FanControl](FanControl)、HTTP API 和蓝牙代理。

| 选择版本 | 适用需求 |
|---|---|
| **Basic** | 手动调速，或使用电脑、Home Assistant 提供的曲线，无需本地探头 |
| **DS18B20** | 在基础版上增加[本地温控](Temperature-Control)，最多接 4 个探头 |
| **DS18B20 + 雷达** | 在温控版上增加 [LD2402G 人体存在与距离检测](Radar) |

## 固件语言

英文版 `-en` 使用 `Fan 1`、`Temp A` 等实体名，中文版 `-zh` 使用「风扇 1」「温度 A」等名称。两者的引脚和控制逻辑相同。更换语言后请核对 Home Assistant 实体 ID、HTTP 路径和 FanControl 的 `Language` 设置。

## Release 产物

在 [Releases](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases) 中先按功能找文件名前缀，再按刷写方式选择后缀。

| 中文版 | 文件名前缀 |
|---|---|
| Basic | `v2.0-basic-zh` |
| DS18B20 | `v2.0-ds18b20-zh` |
| DS18B20 + 雷达 | `v2.0-ds18b20-radar-zh` |

| 用途 | 文件后缀 |
|---|---|
| 首次 USB 刷写或恢复固件，包含引导程序和分区表 | `.firmware.factory.bin` |
| 使用兼容的 OTA 工具无线升级 | `.firmware.ota.bin` |
| 仅手动写入应用分区，需先确认分区布局 | `.firmware.bin` |

**示例**　首次通过 USB 安装中文温控版，选择 `v2.0-ds18b20-zh.firmware.factory.bin`。[继续查看刷写步骤](Getting-Started#23-刷写固件)

## 升级与回滚

1. 记下设备 IP、固件版本、语言、探头绑定和风速上下限。保留一份兼容的旧版本。
2. 保持稳定供电。使用本地 YAML 配置时，先编译，再运行 `esphome upload <config.yaml> --device <设备IP>`。该命令上传本地编译结果。使用下载的二进制文件时，可选兼容的 OTA 工具或 [USB 刷写](Getting-Started#23-刷写固件)。
3. 重启后逐路核对转速和温度源。需要回滚时，换用兼容的旧版本重复操作。若设备无法联网，请[排查 OTA 故障并尝试串口恢复](Troubleshooting#ota-失败)。

原版网页没有固件上传入口。默认 OTA 密码见对应 YAML 文件中的 `ota` 配置，修改过密码的设备请使用自己的设置。

## 归档的构建

**单核板无法启动双核固件。** 当前发布流程跳过下列配置。打开对应目录，找到 `config.yaml`，按下方步骤编译。

| 硬件 | 中文配置 |
|---|---|
| v1.0 | [双核](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/zh/archive/v1.0/dual-core/) · [单核](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/zh/archive/v1.0/single-core/) |
| v2.0 单核 | [Basic](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/zh/archive/v2.0/single-core/basic/) · [DS18B20](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/zh/archive/v2.0/single-core/ds18b20/) · [雷达](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/zh/archive/v2.0/single-core/ds18b20-radar/) |

## 自定义编译

在仓库根目录运行以下命令。示例使用 v2.0 双核中文温控版。其他版本请统一替换配置文件路径，上传时按提示选择 USB 串口。

```bash
python -m pip install esphome
esphome config firmware/zh/v2.0/dual-core/ds18b20/config.yaml
esphome compile firmware/zh/v2.0/dual-core/ds18b20/config.yaml
esphome upload firmware/zh/v2.0/dual-core/ds18b20/config.yaml
```

<details>
<summary>展开 Wi-Fi、密钥、名称和传感器的 YAML 配置示例</summary>

### 预置 Wi-Fi（跳过配网）

```yaml
wifi:
  ssid: "your-ssid"
  password: "your-password"
  ap:                       # 保留热点作为兜底
    ssid: "ESP32-Fan-22810"
    password: ""
```

### 修改 API 密钥与 OTA 密码

```yaml
api:
  encryption:
    key: "改成你自己的 32 字节 base64 密钥"
ota:
  - platform: esphome
    password: "改成你自己的密码"
```

> 修改 API 密钥后，请同步更新 Home Assistant 中保存的密钥。可用 `openssl rand -base64 32` 生成新密钥。

### 修改实体名称

```yaml
fan:
  - platform: speed
    output: fan1_pwm
    name: "机柜风扇"      # 改这里
```

注意连锁影响：

1. HA 中 `entity_id` 会随之变化（如 `fan.xxx_ji_gui_feng_shan`），引用它的自动化/仪表板需要同步更新；
2. HTTP API 的 URL 路径也随之变化（见 [HTTP API](HTTP-API)）；
3. 带 `name_add_mac_suffix: true` 时设备名后缀不受影响，多设备仍不冲突。

> 英文版配置（`firmware/en/`）里的 `name` 默认就是英文（`Fan 1`、`Fan 1 RPM`…），改法完全相同；改名同样会改变 `entity_id` 与 REST 路径。

### 改成每台设备独立命名

```yaml
substitutions:
  device_name: fanctrl-01

esphome:
  name: ${device_name}
  name_add_mac_suffix: false
```

中文命名可读性更好，但会让 URL 需要编码；如果打算大量用 HTTP API，建议直接用英文版配置（实体名已是 `Fan 1` 这类 ASCII 名称），或自己把 `name` 改成 ASCII 名称。开启后缀时 `name` 最长 24 字符（ESPHome 主机名上限 31，后缀占 7），`esp32pwm22810` 远低于限制。

### 加自己的传感器

以 I²C 温湿度传感器为例，添加总线配置，并将新传感器追加到已有的 `sensor` 列表。

```yaml
i2c:
  sda: GPIO27
  scl: GPIO2      # GPIO2 是启动脚，接线时确保上电不被拉低

sensor:
  - platform: sht3xd
    temperature:
      name: "机柜温度"
    humidity:
      name: "机柜湿度"
    update_interval: 30s
```

> 动手前先确认目标引脚没被风扇占用：GPIO16–19（PWM）、GPIO32/33/25/26（转速）、GPIO21/22/23/13（电源开关）、GPIO14（1-Wire）、GPIO4/5（雷达串口）。完整表见 [硬件资料](Hardware#gpio-分配)。

</details>

## CI 构建流程

推送到 `master` 或手动触发[发布工作流](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/blob/master/.github/workflows/build.yml)后，系统编译 3 款固件的中英文版本，检查 6 个应用镜像并按日期发布。同日重复执行会更新同一标签。[完整配置路径](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/blob/master/firmware/README.zh.md) · [开发指南](Development)
