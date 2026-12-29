# ESP32 四路 PWM 风扇控制器

**简体中文** · [English](Home-EN) · [项目介绍](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/blob/master/README_ZH.md) · [固件下载](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)

## 从这里开始

- **成品已预装固件**　[接线、配网并检查转速](Getting-Started)。打开浏览器就能测试风扇，无需先刷机或安装软件。
- **空白板或准备升级**　[确认硬件版本并选择固件](Firmware)。当前发布包适用于 v2.0 双核板。
- **设备工作异常**　[按现象排查](Troubleshooting)，或查看[常见问题](FAQ)。

## 选择控制方式

| 我想做什么 | 使用指南 |
|---|---|
| 用手机或电脑直接调速 | [Web 控制面板](Getting-Started#25-web-控制面板) |
| 让风扇跟随电脑的 CPU 或 GPU 温度 | [Windows FanControl 插件](FanControl) |
| 制作仪表板或设置自动化 | [Home Assistant](Home-Assistant) |
| 让控制板在断网时也能按温度调速 | [DS18B20 本地温控](Temperature-Control) |
| 检测人体存在和距离 | [LD2402G 毫米波雷达](Radar) |
| 用脚本读取转速、控制风扇 | [HTTP API](HTTP-API) |

同一路风扇只交给一个调速程序，其他平台仍可监控转速。电脑接管调速后如果断线，请[检查风扇输出并恢复温度绑定](FanControl#断线与异常恢复)。

## 接口与参考资料

[引脚与硬件文件](Hardware) · [实体与参数](Entities) · [开发指南](Development) · [更新记录](Changelog)

![FAN1–FAN4 风扇接口、直流供电、USB-C、温度端子及扩展排针](https://raw.githubusercontent.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/master/docs/images/hardware/interface-map-zh.webp)
