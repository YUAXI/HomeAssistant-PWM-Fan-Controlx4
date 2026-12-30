<h1 align="center">ESP32 PWM Fan Controller ×4</h1>

<p align="center">
  <strong>Four independent fans</strong> · Power switching · Onboard temperature control
</p>

<p align="center">
  <a href="https://esphome.io/"><img src="./docs/images/platforms/esphome.svg" alt="ESPHome"/></a>
  <a href="https://www.home-assistant.io/"><img src="./docs/images/platforms/home-assistant.svg" alt="Home Assistant"/></a>
  <a href="https://getfancontrol.com/"><img src="./docs/images/platforms/fancontrol.svg" alt="FanControl"/></a>
</p>

<p align="center"><strong>English</strong> · <a href="./README.zh.md">简体中文</a></p>

<p align="center">
  <a href="#quick-start">Setup</a> ·
  <a href="#firmware-downloads">Firmware</a> ·
  <a href="./docs/wiki/en/FanControl-EN.md">FanControl</a> ·
  <a href="#hardware-files">Board</a> ·
  <a href="https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/Home-EN">Wiki</a>
</p>

This ESPHome controller runs up to four 12 V PWM fans in a NAS, server, or network cabinet. Adjust speeds in a browser, follow CPU or GPU temperatures on a Windows PC, or let the board respond to temperature probes inside the cabinet.

<p align="center">
  <img src="./docs/images/hardware/interface-map-en.webp" width="760" alt="Board layout showing FAN1–FAN4, 12 V input, USB-C, temperature probe terminal and expansion header"/>
</p>

## Key features

- **Independent fan control.** Set each fan to 1–100% PWM and monitor its speed in RPM. Switching a channel off cuts power to that fan.
- **Onboard temperature control.** Both sensor builds support up to four DS18B20 probes. Assign each fan a probe, temperature range and speed limits. The board runs the curves even when Home Assistant is offline.
- **Wireless management.** All v2.0 builds include Wi-Fi setup, a web panel, over-the-air updates and a Bluetooth proxy.

## Platforms and controls

| Platform and guide | What you can do |
|---|---|
| [Web panel](#quick-start) | Adjust speeds and check RPM in a browser. |
| [FanControl](./docs/wiki/en/FanControl-EN.md) | Follow CPU or GPU temperatures on Windows. [Download plugin ZIP](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) |
| [Home Assistant](./docs/wiki/en/Home-Assistant-EN.md) | Add the ESPHome device and automate cooling. |
| [HTTP REST API](./docs/wiki/en/HTTP-API-EN.md) | Read RPM and set speeds from Python or other scripts. |
| [ESPHome](./docs/wiki/en/Firmware-EN.md) | Customize the YAML configuration and build firmware. |

> **Using FanControl?** Give each channel one controller at a time. If the PC crashes or loses its connection, fans may stay at their last setting, including off. Check RPM and probe assignments in the web panel. [Recover after a disconnect](./docs/wiki/en/FanControl-EN.md#recover-after-a-disconnect).

<details open>
<summary>View the Home Assistant device page and dashboard</summary>

[![Home Assistant device page with four fan controls and temperature source settings](./docs/images/screenshots/ha-device-en.png)](./docs/images/screenshots/ha-device-en.png)
[![Rack dashboard showing CPU temperature and Fan 2 speed over five minutes](./docs/images/screenshots/ha-dashboard-en.png)](./docs/images/screenshots/ha-dashboard-en.png)

</details>

## Quick start

**If your board came with firmware installed, start here.** For a blank board or a different feature set, [choose a firmware build](#firmware-downloads) first.

1. **Connect the fans.** With power disconnected, plug 4-pin PWM fans into FAN1–FAN4. Connect a 12 V DC supply rated for at least 2 A with headroom above the fans’ combined current. USB-C is for flashing and debugging only.
2. **Set up Wi-Fi.** Join `ESP32-Fan-22810` from a phone or computer. Open `http://192.168.4.1`, select your Wi-Fi network and enter its password.
3. **Open the web panel.** After the board restarts, rejoin the same network. Find the board in your router’s client list and open `http://<board-ip>` in a browser.
4. **Test one fan.** On either sensor build, set that channel’s temperature source to **Unbound** first. Turn the fan on, set it to 50% and check for an RPM reading. Select the probe again to resume automatic control.

The stock web panel and HTTP API accept requests without a password. Keep the board on a trusted local network.

[Full setup and flashing guide](./docs/wiki/en/Getting-Started-EN.md) · [Troubleshoot a stopped fan or connection issue](./docs/wiki/en/Troubleshooting-EN.md)

## Firmware downloads

**Check your hardware first.** Current releases target **dual-core v2.0 boards**. For v1.0 or single-core boards, compile the matching [archived configuration](./firmware/en/archive/). Single-core boards cannot boot dual-core firmware.

| Choose a build | English filename prefix |
|---|---|
| **Basic** · Web, Home Assistant and FanControl | `v2.0-basic-en` |
| **DS18B20** · Adds local temperature control to Basic | `v2.0-ds18b20-en` |
| **DS18B20 + Radar** · Adds presence detection to the temperature build | `v2.0-ds18b20-radar-en` |

Each build comes in English (`-en`) and Chinese (`-zh`). Both languages offer the same features. Entity names and HTTP API paths differ, so match the FanControl plugin’s `Language` setting to the firmware.

**[Download from GitHub Releases](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)** · [First flash](./docs/wiki/en/Getting-Started-EN.md#23-flashing-the-firmware) · [Upgrade or roll back](./docs/wiki/en/Firmware-EN.md#upgrading-and-rolling-back)

## Optional sensors

### DS18B20 temperature control

The default curve cuts fan power at or below 30 °C, reaches 50% PWM at 40 °C and runs at full speed from 50 °C. If a probe reading fails, the board holds the current output.

<p align="center">
  <img src="./docs/images/diagrams/temperature-curve-en.png" width="640" alt="Default temperature curve with a linear ramp from 0% PWM at 30 °C to 100% at 50 °C"/>
</p>

Fans differ in the duty cycle they need to start. Test each fan and set `F-Min` to the lowest value that starts it reliably. [Probe wiring and tuning examples](./docs/wiki/en/Temperature-Control-EN.md)

### LD2402G mmWave radar

The radar build reports presence and distance to Home Assistant. For example, an automation can reduce fan noise when someone approaches the cabinet. [Radar wiring and automation examples](./docs/wiki/en/Radar-EN.md)

## Hardware files

| v2.0 resources | Files |
|---|---|
| PCB and parts | [EasyEDA project](./hardware/v2.0/pcb/pwmx4-pcb-v2.0-easyeda.epro2) · [Gerber](./hardware/v2.0/pcb/pwmx4-pcb-v2.0-gerber.zip) · [BOM](./hardware/v2.0/pcb/pwmx4-pcb-v2.0-bom.xlsx) · [PCB STEP](./hardware/v2.0/pcb/pwmx4-pcb-v2.0.step) |
| Enclosure v2.0 | [Print files and fitting guide](./hardware/v2.0/enclosure/print-files/) · [SolidWorks parts](./hardware/v2.0/enclosure/solidworks/) · [STEP](./hardware/v2.0/enclosure/step/) · [Assembly images and video](./hardware/v2.0/enclosure/assembly-guide/) |
| Enclosure reference | [Exploded view](./docs/images/hardware/enclosure-v2.0-exploded.png) · [v1.0 hardware archive](./hardware/archive/v1.0/) |
| Wiring and revisions | [Pinout and power](./docs/wiki/en/Hardware-EN.md) · [Hardware index by revision](./hardware/README.md) |

## Documentation and development

- **Help** · [Wiki home](./docs/wiki/en/Home-EN.md) · [FAQ](./docs/wiki/en/FAQ-EN.md) · [Troubleshooting](./docs/wiki/en/Troubleshooting-EN.md) · [Entities and parameters](./docs/wiki/en/Entities-EN.md)
- **Source and builds** · [ESPHome configurations](./firmware/README.md) · [FanControl plugin and tests](./fancontrol/) · [Development guide](./docs/wiki/en/Development-EN.md)
- **Images** · [Product sheets, hardware diagrams and screenshots](./docs/images/README.md)
- **History** · [Changelog](./docs/wiki/en/Changelog-EN.md) · [Releases](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)

## Licensing

- **Hardware and documentation.** [Hardware designs](./hardware/LICENSE), [documentation](./docs/LICENSE) and both READMEs use [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode). For noncommercial sharing, credit YUAXI (CoolMaker Lab), retain notices, link to the license and identify changes. Share adaptations under the same terms. For commercial permission, contact [yuaxi0806@gmail.com](mailto:yuaxi0806@gmail.com).
- **Firmware and software.** [Firmware](./firmware/LICENSE), the [FanControl plugin](./fancontrol/LICENSE), [scripts](./scripts/LICENSE), [build workflows](./.github/workflows/LICENSE) and root Git configuration files use the MIT License. Commercial use is allowed. Retain copyright and permission notices in copies or substantial portions of the software.

Versions released under MIT before the [license split](./LICENSE) retain their original MIT terms.

<details>
<summary>GitHub star history</summary>

<a href="https://www.star-history.com/#YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;Date">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date&amp;theme=dark">
    <img src="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date" alt="Cumulative GitHub stars over time">
  </picture>
</a>

</details>
