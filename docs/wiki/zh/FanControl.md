# Windows FanControl 接入

[← 首页](Home) · **中文** · [English](FanControl-EN)

[下载 FanControl.ESPHome.zip](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) · [源码与测试](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/fancontrol) · [FanControl 主程序](https://github.com/Rem0o/FanControl.Releases)

在 Windows 上用 CPU 或 GPU 温度曲线独立调节四路 PWM 风扇，每路自动配对相应的转速传感器。插件通过局域网直连控制板的 [HTTP API](HTTP-API)，Home Assistant 可以同时在线监控。

> **分配曲线前**请先了解[断线与异常恢复](#断线与异常恢复)。电脑崩溃时风扇可能保持最后一次输出，包括停转。

[安装插件](#安装) · [填写配置](#根据固件选择配置) · [分配曲线](#设置曲线与交还控制权) · [校验下载包](#校验下载包)

## 安装

1. 在电脑浏览器打开控制板网页，确认能够访问。原版固件的 HTTP 接口无需密码，请只在可信局域网内使用。插件已在 FanControl V291（.NET 10）和 v2.0 固件上测试。
2. 从系统托盘完全退出 FanControl，解压 ZIP。将 `FanControl.ESPHome.dll` 放入安装目录下的 `Plugins` 文件夹。保留主程序自带的 `FanControl.Plugins.dll`。
3. 把 `FanControl.ESPHome.example.json` 复制到 `Configurations` 文件夹，重命名为 `FanControl.ESPHome.json`。保留原有的 `userConfig.json`。
4. 按下文填写设备地址、固件语言和传感器选项，重启 FanControl。在 **设置 → 插件** 确认出现 **ESPHome PWM x4**。若首页未显示通道，可刷新传感器检测。

## 根据固件选择配置

下方及安装包中的示例适用于中文温控版。请替换设备 IP。**使用 Basic 时，启动 FanControl 前先把两个布尔选项都改为 `false`。**

```json
{
  "Devices": [
    {
      "Name": "ESP32 PWM",
      "Host": "192.0.2.1",
      "Port": 80,
      "Language": "zh",
      "TemperatureSensors": true,
      "ManageBindings": true
    }
  ]
}
```

| 参数 | 如何选择 |
|---|---|
| `TemperatureSensors` | Basic 填 `false`。温控版和雷达版需读取温度 A–D 时填 `true`。 |
| `ManageBindings` | Basic 或手动交接填 `false`。只在允许插件自动解除温度绑定时填 `true`。 |

[三款固件](Firmware)都能读取四路转速。

`Language` 以板子网页上的实体语言为准，中文填 `zh`，英文填 `en`。`Host` 只填 IP 或主机名。多块板可在 `Devices` 数组中分别添加对象，使用不同的名称和地址。建议在路由器上固定 IP，避免地址变更后需要重新配对曲线。

## 设置曲线与交还控制权

- 先核对风扇编号和转速，再用 CPU 或 GPU 温度创建曲线，分配给目标通道。自动校准可能停转风扇。设为 0% 会切断供电，1–100% 对应 100 档 PWM。转速约每 4 秒更新一次，温度约每 5 秒更新一次，未接探头显示为不可用。
- 开启 `ManageBindings` 后，插件在第一次下发指令时将原输出和温度源记录在内存中，把该路温度源改为“未绑定”并读回确认。关闭或省略该选项时，已绑定的通道会拒绝调速。请避免 [Home Assistant 自动化](Home-Assistant) 同时控制同一路。
- 停用该路控制或正常退出时，插件会尝试恢复原输出和温度绑定。卸载前请在设备网页核对恢复结果，再退出 FanControl 并移除插件 DLL。

## 断线与异常恢复

**控制板会保存“未绑定”状态。** 电脑崩溃或断网时，风扇可能保持最后一次输出，包括停转。插件运行期间会尝试重连，当前固件没有针对电脑控制的心跳保护。异常退出后请打开设备网页，检查各路开关，将 F1-Src 至 F4-Src 恢复为所需温度源，核对实际转速和[本地温控](Temperature-Control)。

如果未使用 Home Assistant 时控制板约每 15 分钟重启一次，请检查 [ESPHome 原生 API 超时设置](https://esphome.io/components/api/)。HTTP 请求不会维持原生 API 连接。仅使用 HTTP 时可在现有 `api:` 下添加 `reboot_timeout: 0s`，保留加密配置后重新编译刷写。

## 校验下载包

在下载目录用 PowerShell 运行 `Get-FileHash .\FanControl.ESPHome.zip -Algorithm SHA256`。2026-12-27 发布包的 SHA-256 为 `258fe68a56fd57c5e7b2c73180955756c31d581e54cf442e9a9dd51f6351ba36`。
