# 快速上手

[← 首页](Home) · **中文** · [English](Getting-Started-EN)

**首次测试的目标**是用浏览器调节一路风扇的速度，并确认能读到转速。

| 设备状态 | 从哪一步开始 |
|---|---|
| 已预装固件 | [接线供电](#21-开箱与供电)后[首次配网](#22-首次配网)，跳过刷机步骤 |
| 空白板或需要恢复固件 | [选好固件](Firmware)，再[通过 USB 刷写](#23-刷写固件) |
| 已经联网 | [测试风扇](#25-web-控制面板)或[升级固件](Firmware#升级与回滚) |

## 2.1 开箱与供电

1. 断电后，将一把 12 V 的 4 针 PWM 风扇接到 **FAN1**。首次测试只接这一路即可。
2. 通过 5.5 × 2.5 mm 圆口接入 **12 V 直流电源**，建议至少 2 A，并按所有风扇的总电流留出余量。USB-C 仅用于刷写和调试。
3. 刚上电时风扇可能保持停转。先确认能否找到配网热点，再测试风扇。

<details>
<summary>查看接线实物和接口位置</summary>

![控制板与风扇测试接线](https://raw.githubusercontent.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/master/docs/images/hardware/fan-test-setup.jpg)

[接口图与引脚分配](Hardware)

</details>

## 2.2 首次配网

1. 手机或电脑连接无密码热点 `ESP32-Fan-22810`。手机提示无法上网时，选择继续连接。
2. 打开 `http://192.168.4.1`，选择要接入的 Wi-Fi，输入密码并保存。
3. 控制板联网后，手机或电脑也连回同一网络。在路由器的设备列表中查找类似 `esp32pwm22810-a1b2c3` 的设备。
4. 在浏览器中打开控制板的**新 IP 地址**，先[测试一路风扇](#25-web-控制面板)，再接入其他控制软件。

`192.168.4.1` 仅用于连接热点时配网。找不到热点时，先确认控制板是否已接入原来的 Wi-Fi。[排查配网问题](Troubleshooting#配网失败--连不上-wi-fi)

## 2.3 刷写固件

### 先选固件

能打开设备网页且现有功能满足需求时，可跳过本节。先[核对硬件版本和文件名](Firmware)，再下载匹配的 `.firmware.factory.bin`。单核板无法启动双核固件。

1. 用 USB-C 数据线连接控制板和电脑，在 Chrome 或 Edge 中打开 [ESPHome Web](https://web.esphome.io/)。
2. 点击 **Connect**，选择这块板对应的 CH340 串口。
3. 点击 **Install**，选择下载的工厂镜像。写入完成前保持连接。
4. 控制板重启后，按[接线供电](#21-开箱与供电)和[首次配网](#22-首次配网)的步骤继续。

<details>
<summary>可选方式 · 用 esptool 刷写空白板</summary>

以下示例适用于 v2.0 双核板的中文 Basic 版。请替换串口和工厂镜像文件名。

```bash
python -m pip install esptool
python -m esptool --chip esp32 --port COM5 --baud 460800 write_flash 0x0 v2.0-basic-zh.firmware.factory.bin
```

Linux 或 macOS 可使用 `/dev/ttyUSB0`、`/dev/cu.usbserial-…` 等串口。连接不稳定时可尝试将波特率降到 `115200`。[排查串口与刷写问题](Troubleshooting#串口不识别--刷写失败)

</details>

[从 YAML 自行编译](Firmware#自定义编译) · [通过 Wi-Fi 升级](Firmware#升级与回滚)

## 2.4 接入 Home Assistant

在**设置 → 设备与服务**中添加 **ESPHome**，选择自动发现的设备或手动输入 IP。[接入指南](Home-Assistant#添加设备)中有默认 API 密钥和设备截图。只用浏览器或 [Windows FanControl](FanControl) 时可跳过这一步。

## 2.5 Web 控制面板

在同一可信局域网内打开 `http://设备IP/`。原版固件的网页和 HTTP API 无需密码。

1. 温控版和雷达版先记下 **F1-Src** 的原值，再选「未绑定」。暂停其他程序对 FAN1 的控制。Basic 版没有温度源选择项。
2. 打开「风扇 1」，将速度设为 **50%**，等待几秒，让「风扇 1 转速」刷新。
3. 确认风扇实际转动且转速大于零。[风扇不转](Troubleshooting#风扇不转) · [转速一直为零](Troubleshooting#转速为-0-或乱跳)
4. 需要[本地温控](Temperature-Control)时恢复原来的探头绑定，手动调速时保留「未绑定」。

## 2.6 多台设备同时接入

相同硬件可复用同一份兼容固件。默认配置启用 `name_add_mac_suffix: true`，设备名末尾的六位十六进制字符来自 MAC 地址。分配曲线前，在路由器、网页和 Home Assistant 中核对后缀。

| 示例 | 名称或地址 |
|---|---|
| Home Assistant | `ESP32 PWM 22810 a1b2c3` |
| 支持 mDNS 的网络 | `http://esp32pwm22810-a1b2c3.local/` |

[解决多设备重名](Troubleshooting#实体重复--设备互相覆盖) · [自定义名称](Firmware#自定义编译)

### 用 BOOT 恢复出厂设置

**此操作会清除 Wi-Fi 凭据、风扇状态和本机控制参数。** 在支持该功能的 v2.0 双核固件上，等设备正常启动后，长按 **BOOT 至少 10 秒**再松开。全程保持供电，重启后[重新配网](#22-首次配网)。

按住 BOOT 时按 RES（RST）会进入下载模式。只想重启时单独按 RES 即可。
