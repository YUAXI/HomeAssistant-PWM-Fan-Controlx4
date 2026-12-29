# ESP32 PWM Fan Controller ×4

**English** · [简体中文](Home) · [Project overview](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/blob/master/readme.md) · [Releases](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)

## Start here

- **Preflashed controller** — [Connect the fans, join Wi-Fi and check RPM](Getting-Started-EN). You can test a fan in a browser before installing any software.
- **Blank board or upgrade** — [Identify the board and choose firmware](Firmware-EN). Current releases are for dual-core v2.0 boards.
- **Something went wrong** — [Find your symptom](Troubleshooting-EN) or [check the FAQ](FAQ-EN).

## Choose how to control the fans

| I want to… | Guide |
|---|---|
| Adjust a fan from a phone or computer | [Web panel](Getting-Started-EN#25-web-control-panel) |
| Follow CPU or GPU temperatures in Windows | [FanControl plugin](FanControl-EN) |
| Build a dashboard or automation | [Home Assistant](Home-Assistant-EN) |
| Run a temperature curve on the board while offline | [DS18B20 probes](Temperature-Control-EN) |
| Detect presence and distance | [LD2402G radar](Radar-EN) |
| Read RPM or set speeds from a script | [HTTP API](HTTP-API-EN) |

Use one speed controller per channel. Other tools can still monitor RPM. If a PC loses its connection while controlling a fan, [check the output and restore probe control](FanControl-EN#recover-after-a-disconnect).

## Board and reference

[Pinout and hardware files](Hardware-EN) · [Entities and settings](Entities-EN) · [Development](Development-EN) · [Changelog](Changelog-EN)

![FAN1–FAN4, DC input, USB-C, temperature terminal and expansion header](https://raw.githubusercontent.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/master/docs/images/hardware/interface-map-en.webp)
