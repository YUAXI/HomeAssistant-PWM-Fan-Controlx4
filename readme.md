# HomeAssistant-PWM-Fan-Controlx4

<p align="center"><a href="readme.md">English</a> · <a href="README_ZH.md">中文</a></p>

An ESPHome-based 4-channel PWM fan controller with Home Assistant integration, a Web control panel, and an HTTP REST API. Each fan can be controlled and monitored independently. The v2.0 firmware also supports DS18B20 temperature control and LD2402G mmWave radar expansion.

<p align="center">
  <a href="./docs/images/product/en/product-overview.png"><img src="./docs/images/product/en/product-overview.png" width="32%" alt="Four-channel PWM fan controller"/></a>
  <a href="./docs/images/product/en/home-assistant.png"><img src="./docs/images/product/en/home-assistant.png" width="32%" alt="Fan switches and RPM readings in Home Assistant"/></a>
  <a href="./docs/images/product/en/custom-firmware.png"><img src="./docs/images/product/en/custom-firmware.png" width="32%" alt="Custom fan curves and I/O expansion"/></a>
</p>

<p align="center">
  <img src="./docs/images/hardware/interface-map-en.webp" width="900" alt="ESP32 4-channel PWM fan controller interface map"/>
</p>

<p align="center"><em>Board layout: ESP32 MCU, Type-C firmware/debug port, 12V DC jack, 4-pin custom header, four fan ports (FAN1–FAN4) and the 3-pin temperature-sensor terminal.</em></p>

## Documentation / Wiki

**FanControl for Windows** · [Download the plugin (ZIP)](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) · [Setup guide](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl-EN) · [Source and tests](./fancontrol/)

Beyond this README, the project ships a complete bilingual wiki:

| Topic | English | 中文 |
|:------|:--------|:-----|
| Home / navigation | [Wiki home](./docs/wiki/en/Home-EN.md) | [中文首页](./docs/wiki/zh/Home.md) |
| Quick start | [Getting started](./docs/wiki/en/Getting-Started-EN.md) | [快速上手](./docs/wiki/zh/Getting-Started.md) |
| Firmware and builds | [Firmware](./docs/wiki/en/Firmware-EN.md) | [固件版本](./docs/wiki/zh/Firmware.md) |
| Entities and parameters | [Entities](./docs/wiki/en/Entities-EN.md) | [实体参考](./docs/wiki/zh/Entities.md) |
| Temperature control | [Temperature control](./docs/wiki/en/Temperature-Control-EN.md) | [温度控制](./docs/wiki/zh/Temperature-Control.md) |
| mmWave radar | [mmWave radar](./docs/wiki/en/Radar-EN.md) | [毫米波雷达](./docs/wiki/zh/Radar.md) |
| HTTP API | [HTTP API](./docs/wiki/en/HTTP-API-EN.md) | [HTTP API](./docs/wiki/zh/HTTP-API.md) |
| FanControl for Windows | [FanControl setup](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl-EN) | [FanControl 接入](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl) |
| HA integration and automations | [Home Assistant](./docs/wiki/en/Home-Assistant-EN.md) | [Home Assistant](./docs/wiki/zh/Home-Assistant.md) |
| Hardware | [Hardware](./docs/wiki/en/Hardware-EN.md) | [硬件资料](./docs/wiki/zh/Hardware.md) |
| Troubleshooting | [Troubleshooting](./docs/wiki/en/Troubleshooting-EN.md) | [故障排查](./docs/wiki/zh/Troubleshooting.md) |
| FAQ | [FAQ](./docs/wiki/en/FAQ-EN.md) | [常见问题](./docs/wiki/zh/FAQ.md) |
| Development | [Development](./docs/wiki/en/Development-EN.md) | [开发指南](./docs/wiki/zh/Development.md) |
| Changelog | [Changelog](./docs/wiki/en/Changelog-EN.md) | [更新记录](./docs/wiki/zh/Changelog.md) |

> The wiki sources live in [`docs/wiki/`](./docs/wiki/) and can be published to the GitHub Wiki in one command — see [docs/wiki/README.md](./docs/wiki/README.md) for the publishing workflow and conventions.

## 1. Firmware Versions and Downloads

### 1.1 Check the Hardware First

**Since 2026-11-12 every controller sold is a dual-core model**, and the active firmware is v2.0 built for dual-core operation. The whole v1.0 line (dual-core and single-core) and the v2.0 single-core variants shipped before that date are archived under [`firmware/*/archive/`](./firmware/en/archive/) and are only intended for older hardware.

> A single-core board cannot boot dual-core firmware — owners of an older single-core controller must flash the matching archived single-core build. The other direction is safe: a dual-core board can also run the archived single-core firmware, it just leaves one core idle. v1.0 builds remain available as archived configs for v1.0 boards.

### 1.2 Firmware Selection

| Firmware | CPU | Main Features | Recommended Use |
|:---------|:---:|:--------------|:----------------|
| **v2.0 Basic** | Dual-core | Basic 4-channel fan control, RPM display, Web UI, HTTP API, diagnostics, BLE Proxy | v2.0 hardware without local temperature or radar control |
| **v2.0 DS18B20** | Dual-core | v2.0 Basic features + up to 4 DS18B20 sensors + local automatic speed control | Standalone cooling for servers, racks, and NAS devices |
| **v2.0 DS18B20 + Radar** | Dual-core | DS18B20 features + LD2402G 24GHz mmWave presence detection | Smart home scenarios requiring presence-based fan automation |

> **v1.0 is archived.** Both the v1.0 dual-core and v1.0 single-core configurations live in [`firmware/en/archive/v1.0/`](./firmware/en/archive/v1.0/) and [`firmware/zh/archive/v1.0/`](./firmware/zh/archive/v1.0/); they are no longer built by CI or published in Releases.

All firmware variants support:

- Independent PWM control of 4 fans from 1-100%, including complete power shutdown.
- RPM readings for all 4 fans.
- Home Assistant ESPHome integration, a Web control panel, and an HTTP REST API.
- Diagnostic entities for uptime, Wi-Fi signal, IP address, SSID, and ESPHome version.
- BLE Proxy for extending Home Assistant Bluetooth coverage.

### 1.3 Feature Comparison

| Feature | v2.0 Basic | v2.0 DS18B20 | v2.0 + Radar |
|:--------|:----------:|:------------:|:------------:|
| 4-channel PWM fan control | ✅ | ✅ | ✅ |
| Complete power shutdown | ✅ | ✅ | ✅ |
| Real-time RPM display | ✅ | ✅ | ✅ |
| Web UI / HTTP API | ✅ | ✅ | ✅ |
| FanControl plugin for Windows | ✅ | ✅ | ✅ |
| Diagnostic entities | ✅ | ✅ | ✅ |
| BLE Proxy | ✅ | ✅ | ✅ |
| DS18B20 temperature control | - | ✅ | ✅ |
| LD2402G mmWave radar | - | - | ✅ |

The archived v1.0 and single-core builds provide the same feature set as their v2.0 counterparts (v1.0 lacks temperature and radar support); only the CPU scheduling differs.

### 1.4 Download Pre-built Firmware

Firmware is compiled and published automatically by GitHub Actions:

[Go to GitHub Releases](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases)

Each firmware variant includes these 3 file types:

| File Suffix | Purpose |
|:------------|:--------|
| `.firmware.bin` | Standard firmware for regular flashing |
| `.firmware.factory.bin` | Factory firmware for a complete factory reset |
| `.firmware.ota.bin` | OTA upgrade firmware for networked devices |

Release names and their corresponding configuration files. Every active version
is built in two languages — **English is the primary/recommended build**, Chinese
keeps the original entity names:

| Release Name | Language | Configuration File |
|:-------------|:---------|:-------------------|
| `v2.0-basic-en` | English | `firmware/en/v2.0/dual-core/basic/config.yaml` |
| `v2.0-basic-zh` | Chinese | `firmware/zh/v2.0/dual-core/basic/config.yaml` |
| `v2.0-ds18b20-en` | English | `firmware/en/v2.0/dual-core/ds18b20/config.yaml` |
| `v2.0-ds18b20-zh` | Chinese | `firmware/zh/v2.0/dual-core/ds18b20/config.yaml` |
| `v2.0-ds18b20-radar-en` | English | `firmware/en/v2.0/dual-core/ds18b20-radar/config.yaml` |
| `v2.0-ds18b20-radar-zh` | Chinese | `firmware/zh/v2.0/dual-core/ds18b20-radar/config.yaml` |

> **v1.0 and all single-core builds are archived**, not published as release
> artifacts. The configs remain in `firmware/en/archive/` and
> `firmware/zh/archive/` (v1.0 dual-core and single-core, plus the
> pre-2026-11-12 v2.0 single-core variants) if you need to compile one for an
> older board.

The full firmware catalogue, including the language and active/archive
comparison, is in [`firmware/README.md`](./firmware/README.md).

### 1.5 Custom Compilation

To change Wi-Fi, entity names, or other ESPHome settings, edit the corresponding `config.yaml` above and compile or flash it with ESPHome. All active configurations use the ESP32 DevKit board, the ESP-IDF framework, and both CPU cores; only the archived single-core builds set `CONFIG_FREERTOS_UNICORE: "y"`.

### 1.6 Multiple Devices and Device Naming

Every firmware variant enables `name_add_mac_suffix: true`:

- **The same firmware binary can be flashed to any number of devices** — no per-device compilation required.
- At boot, each device appends the last 3 bytes of its own MAC address to its name: the node name looks like `esp32pwm22810-a1b2c3`, and the Home Assistant device name looks like `ESP32 PWM 22810 a1b2c3`.
- Entity IDs carry the same suffix (for example `fan.esp32_pwm_22810_a1b2c3_fan_1` in the English firmware), so several controllers in one network never collide.
- The mDNS hostname (`<node name>.local`) and the OTA target address include the suffix as well.

> **Why this is required**: Home Assistant identifies an ESPHome device by the `name` compiled into its firmware. When several devices share one `name`, HA starts [name conflict resolution](https://www.home-assistant.io/integrations/esphome/#reconfiguration-and-device-replacement), which only offers **Migrate** or **Overwrite** — the device added later overwrites the existing one, and the two can never coexist.

To get tidier names (for example `fanctrl-01`), compile one binary per device with a substitution instead:

```yaml
substitutions:
  device_name: fanctrl-01

esphome:
  name: ${device_name}
  name_add_mac_suffix: false
```

Note: with the suffix enabled, `name` is limited to 24 characters (the ESPHome hostname limit is 31 characters and the suffix takes 7), which `esp32pwm22810` is well below.

## 2. Quick Start

### 2.1 Power Supply

| Power Method | Interface | Voltage | Description |
|:-------------|:----------|:--------|:------------|
| **DC jack (recommended)** | DC barrel jack, 5.5×2.5 mm (5525) | 12V / 2A or higher | Normal operation; powers the fans and ESP32 |
| Type-C port | USB-C | 5V | Flashing and debugging only; cannot drive the fans normally |

### 2.2 First-time Wi-Fi Setup

After startup, the device creates an open Wi-Fi hotspot named `ESP32-Fan-22810`:

1. Connect to `ESP32-Fan-22810` with a phone or computer.
2. Open `http://192.168.4.1` (recommended). The mDNS hostname carries the MAC suffix, for example `http://esp32pwm22810-xxxxxx.local`.
3. Select the target Wi-Fi network and enter its password.
4. The device connects and reboots automatically.

To skip first-time setup, set `wifi.ssid` and `wifi.password` in the configuration file before flashing.

#### Factory reset with BOOT

With a v2.0 dual-core firmware build that supports this feature, let the controller start normally, then **hold BOOT for at least 10 seconds and release it**. The controller clears saved Wi-Fi credentials, fan states and local control settings, then restarts. With the default firmware, reconnect to the `ESP32-Fan-22810` hotspot to set up Wi-Fi again.

RES (RST) resets the chip. Holding BOOT while pressing RES or applying power selects download mode for flashing.

### 2.3 Flash the Firmware

Connect the device to a computer with a Type-C cable, select the firmware matching the hardware, and flash it with the ESPHome flashing tool or `esptool` — flash the very same `.bin` to every device. Once the device is online, use `.firmware.ota.bin` for remote updates and point the OTA target at that device's own IP or hostname.

### 2.4 Add the Device to Home Assistant

Make sure the Home Assistant ESPHome integration is installed:

1. Open **Settings → Devices & Services → Add Integration** and search for **ESPHome**.
2. Select the discovered `ESP32 PWM 22810 xxxxxx` (`xxxxxx` is that device's MAC suffix), or enter its IP address manually.
3. Enter the API encryption key from the configuration files:

   ```text
   LqGIGJ3qyRc+6X6hsMe5vAms+Jyh2lOMh1FQu8yyuzk=
   ```

The following entities are normally created:

| Entity Type | Count | Description |
|:------------|:-----:|:------------|
| Fan | 4 | Independent on/off and 1-100% speed control |
| RPM sensor | 4 | Unit: RPM |
| Temperature sensor | 4 | Only in v2.0 DS18B20 and Radar firmware; Temp A/B/C/D |
| BLE Proxy | 1 | BLE Proxy node |
| Diagnostic entities | Several | Uptime, Wi-Fi signal, IP, SSID, ESPHome version, etc. |

### 2.5 Web Control Panel

Open `http://device-ip` in a browser to access the Web control panel without Home Assistant. The panel shows all 4 fan states, allows independent speed adjustment, and displays device information.

### 2.6 Adding Several Devices Right Away

Because each device carries its own MAC suffix, you can repeat the same steps for any number of controllers: pick the discovered `ESP32 PWM 22810 xxxxxx` under **Settings → Devices & Services** and enter the same API encryption key — the devices coexist as separate entries.

If a device was added earlier while running the old, identically named firmware, delete that stale entry first (**Settings → Devices & Services → ESPHome → Delete**) and add the device again. The name suffix is the last 3 bytes of that device's MAC address, so compare it with the router's DHCP list or the device page to avoid mixing devices up.

### 2.7 Control fans from Windows with FanControl

The [FanControl](https://github.com/Rem0o/FanControl.Releases) plugin pairs four PWM controls with their RPM readings over the LAN. Use CPU or GPU curves on any v2.0 variant. DS18B20 builds also expose up to four temperature probes. Tested with FanControl V291 (.NET 10).

1. Exit FanControl from the tray. [Download and extract the ZIP](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip). Copy `FanControl.ESPHome.dll` into `Plugins` in the FanControl installation folder.
2. Copy the example JSON to `Configurations/FanControl.ESPHome.json`. Set `Host` to the board IP and `Language` to `en` for English firmware or `zh` for Chinese. Set `TemperatureSensors` to `false` for Basic.
3. Restart FanControl. Check **Settings → Plugins → ESPHome PWM x4**, then assign a curve to the desired channel. A 0% command cuts power.

The sample enables automatic unbinding while a channel is under PC control. A crash or network loss may leave that channel unbound at its last output. Read the [handover and recovery instructions](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl-EN) before enabling control.

## 3. v2.0 Temperature and Radar Features

### 3.1 DS18B20 Wiring

Connect DS18B20 sensors to the onboard **GPIO14** 3-pin header using the 1-Wire bus:

| DS18B20 Pin | Connection |
|:-----------:|:-----------|
| VCC | 3.3V or 5V |
| GND | GND |
| DATA | GPIO14 |

The board includes a pull-up resistor. Up to 4 DS18B20 sensors can be connected in parallel to GPIO14 and are named **Temp A, Temp B, Temp C, and Temp D** according to their bus index.

### 3.2 Local Temperature Control

This section applies to `v2.0-ds18b20` and `v2.0-ds18b20-radar`. In the Home Assistant device page for **ESP32 PWM 22810 xxxxxx**, configure a temperature source and parameters for each fan:

| Parameter | Description | Default |
|:----------|:------------|:-------:|
| Temperature source `F-Src` | Select unbound or Temp A/B/C/D | Fans 1-4 use A-D respectively |
| Trigger temperature `T-Min` | At or below this temperature, power the fan off | 30°C |
| Full-speed temperature `T-Max` | At or above this temperature, use the maximum speed | 50°C |
| Minimum speed `F-Min` | Minimum speed in the linear control range | 0% |
| Maximum speed `F-Max` | Maximum speed in the linear control range | 100% |

Control logic:

```text
Temperature ≤ T-Min                   → Completely power off the fan
T-Min < Temperature < T-Max           → Linear proportional speed control
Temperature ≥ T-Max                   → Run at F-Max
Temperature read failure              → Keep the current speed and state
```

These parameters persist across power cycles. A fan with no bound temperature source is not controlled by the local temperature logic and can still be controlled manually through Home Assistant, the Web UI, or the HTTP API.

### 3.3 LD2402G Radar Interface

The radar UART is enabled only by `v2.0-ds18b20-radar`:

| Radar Pin | Controller Pin |
|:----------|:---------------|
| TX | GPIO4 (UART RX) |
| RX | GPIO5 (UART TX) |
| Power / Ground | 5V / GND on the v2.0 developer header |

The UART speed is `115200`. The radar firmware provides target presence and target distance entities, plus configurable minimum and maximum distance filters. The default range is `0.10-1.5 m`. Use Home Assistant automations to link radar presence with fan and temperature control.

## 4. Home Assistant Temperature Automation

The v2.0 DS18B20 firmware already supports local temperature control. The following method works with all firmware versions and is especially useful for v2.0 Basic, the archived v1.0 builds, or for external temperature sources such as CPU and ambient temperature sensors exposed by Home Assistant.

### 4.1 Configuration Steps

1. Open Home Assistant → **Automations & Scenes → Create Automation**.
2. Select **More → Edit in YAML** in the top-right corner.
3. Paste the template below.
4. Replace the temperature sensor and fan entity IDs, then save.

### 4.2 YAML Template

```yaml
alias: "Smart Fan Linear Speed Control"
description: "Linearly controls fan PWM duty cycle based on temperature sensor readings"
mode: restart

trigger:
  - platform: state
    entity_id: sensor.nas_temperature_x86_pkg_temp  # Change this

condition:
  - condition: template
    value_template: "{{ is_number(states('sensor.nas_temperature_x86_pkg_temp')) }}"  # Change this

action:
  - service: fan.set_percentage
    target:
      entity_id: fan.fan_1  # Change this
    data:
      percentage: >
        {% set current_temp = states('sensor.nas_temperature_x86_pkg_temp') | float(0) %}  {# Change this #}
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

![Temperature vs. Speed](./docs/images/diagrams/speed-chart-en.png)

Common temperature source examples:

| Temperature Source | Integration | Example Entity ID |
|:-------------------|:------------|:------------------|
| PC / server CPU | Glances | `sensor.nas_temperature_x86_pkg_temp` |
| Temperature / humidity sensor | Zigbee2MQTT / ZHA | `sensor.temperature_humidity_sensor_temperature` |
| Air conditioner / heater | Smart AC integration | `climate.living_air_conditioner` |
| Synology NAS | Synology DSM integration | `sensor.synology_disk_1_temperature` |
| Other ESPHome device | ESPHome integration | Use the actual entity ID |

## 5. HTTP REST API

The built-in Web Server accepts LAN HTTP requests for fan control and sensor readings. Use **POST** for control commands and **GET** for status queries. The English firmware uses ASCII entity names, so most URLs need no special encoding (spaces become `%20`); the Chinese build keeps Chinese names and therefore needs full UTF-8 percent-encoding.

### 5.1 Entity and Path Examples

ESPHome generates entity IDs from the configured `name`. The following examples show Fan 1 of the English build:

| Entity Name | HA `entity_id` (example with MAC suffix) | URL Path |
|:------------|:-----------------------------------------|:---------|
| Fan 1 | `fan.esp32_pwm_22810_a1b2c3_fan_1` | `/fan/Fan%201` |
| Fan 1 RPM | `sensor.esp32_pwm_22810_a1b2c3_fan_1_rpm` | `/sensor/Fan%201%20RPM` |

Replace the entity name in the path for other fans. Alternatively, use Home Assistant's `fan.set_percentage` service to avoid handling URL encoding manually.

> The `zh/` builds use names such as `风扇 1` and `风扇 1 转速`, so their paths are percent-encoded (for example `/fan/%E9%A3%8E%E6%89%87%201`).

### 5.2 Python Example

```python
import requests
from urllib.parse import quote

base = "http://10.0.20.83"  # Replace with the device IP

# Turn on Fan 2 and set it to 50%
requests.post(f"{base}/fan/{quote('Fan 2')}/turn_on", params={"speed_level": 50})

# Turn off Fan 2
requests.post(f"{base}/fan/{quote('Fan 2')}/turn_off")

# Read the RPM of Fan 1
response = requests.get(f"{base}/sensor/{quote('Fan 1 RPM')}")
if response.status_code == 200:
    print("Current RPM:", response.json()["value"])
```

## 6. Hardware Files and Interfaces

### 6.1 Hardware Files

v2.0 is the recommended hardware version:

| Type | v2.0 File | v1.0 File |
|:-----|:----------|:----------|
| PCB Gerber | [gerber.zip](./hardware/v2.0/pcb/gerber.zip) | [gerber.zip](./hardware/v1.0/pcb/gerber.zip) |
| BOM | [bom.xlsx](./hardware/v2.0/pcb/bom.xlsx) | [bom.xlsx](./hardware/v1.0/pcb/bom.xlsx) |
| LCSC EDA project | [project.epro2](./hardware/v2.0/pcb/project.epro2) | [project.epro2](./hardware/v1.0/pcb/project.epro2) |
| Enclosure body | [case.STEP](./hardware/v2.0/3d-models/print/case.STEP) | [case.step](./hardware/v1.0/3d-models/print/case.step) |
| Top cover | [top-cover.STEP](./hardware/v2.0/3d-models/print/top-cover.STEP) | [top-cover.step](./hardware/v1.0/3d-models/print/top-cover.step) |

### 6.2 Fan Pin Mapping

| Fan | PWM Output | Tachometer Input | Power Management |
|:---:|:----------:|:----------------:|:----------------:|
| Fan1 | GPIO16 | GPIO32 | GPIO21 |
| Fan2 | GPIO17 | GPIO33 | GPIO22 |
| Fan3 | GPIO18 | GPIO25 | GPIO23 |
| Fan4 | GPIO19 | GPIO26 | GPIO13 |

Additional v2.0 interfaces:

| Interface | Description |
|:----------|:------------|
| GPIO14 (3-pin header) | DS18B20 1-Wire temperature bus |
| 4-pin developer header (5V / GND / GPIO5 / GPIO4) | Expansion for LD2402G radar, RS485, and other peripherals |

### 6.3 Hardware Design Highlights

- **Fan power control**: `TPS22810DBVR` directly cuts fan power for complete shutdown.
- **Power scheme**: 12V → 5V (`TPS5430DDAR` DC-DC) → 3.3V (`AMS1117-3.3`).
- **USB-to-Serial**: Onboard `CH340C` for flashing and debugging over Type-C.

## 7. Changelog

| Date | Changes |
|:-----|:--------|
| 2026-12-27 | Published the [FanControl plugin](./fancontrol/) for Windows with four PWM controls, RPM feedback and optional DS18B20 readings. |
| 2026-12-06 | Added factory reset to the v2.0 dual-core firmware. After startup, hold BOOT for at least 10 seconds and release it to clear saved Wi-Fi credentials, fan states and local control settings. The controller then restarts. |

<details>
<summary>View earlier updates</summary>

| Date | Changes |
|:-----|:--------|
| 2026-11-15 | The **entire v1.0 line** (dual-core and single-core) was archived to `firmware/*/archive/v1.0/`; Releases now contain only the v2.0 dual-core builds (6 artifacts: 3 variants × 2 languages). |
| 2026-11-14 | v2.0 firmware is now built for **dual-core** operation (all controllers sold after 2026-11-12 are dual-core); single-core builds were moved to `firmware/*/archive/` and are no longer published as release artifacts. |
| 2026-11-14 | English-first release: pure-English firmware configs for every variant in `firmware/en/`, Chinese originals moved to `firmware/zh/`, and English promoted to the primary repository language (`readme.md`). |
| 2026-11-09 | Added a bilingual wiki (`docs/wiki/`): quick start, firmware, entity reference, temperature control, mmWave radar, HTTP API, HA automations, hardware, troubleshooting, FAQ, development guide, and changelog. |
| 2026-10-14 | Firmware now enables `name_add_mac_suffix`: one binary can be flashed to many devices and each one is added to HA separately instead of overwriting the previous device. |
| 2026-08-16 | Fans are powered off when automatic control temperature is at or below `T-Min`, and restart when the temperature rises. |
| 2026-07-10 | On DS18B20 read failure, keep the current fan speed and remove forced full-speed protection. |
| 2026-07-01 | Added BLE Proxy to all variants; enabled CI firmware builds and Release publishing; removed pre-built firmware from the repository. |
| v2.0 | Added DS18B20 temperature control, the mmWave radar firmware, and the v2.0 hardware design. |
| v1.0 | Added the Web UI, HTTP REST API, and diagnostic entities. |

</details>

## 8. License

We want hobbyists to feel free to build and modify their own controllers while discouraging anyone from using our board and enclosure designs to mass-produce and sell units without credit or permission.

- **Hardware and documentation** — [Hardware designs](./hardware/LICENSE), [documentation](./docs/LICENSE) and both root READMEs use [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/legalcode). Personal DIY builds and noncommercial modifications are welcome. When sharing, credit YUAXI (CoolMaker Lab), link to the license and note any changes. Share adaptations under the same terms. Commercial use requires separate permission.
- **Firmware and software** — [Firmware](./firmware/LICENSE), the [FanControl plugin](./fancontrol/LICENSE), [scripts](./scripts/LICENSE), [build workflows](./.github/workflows/LICENSE) and the root Git configuration files use the MIT License. Commercial use is allowed. Keep the copyright and permission notices in copies or substantial portions of the software.

Versions released under MIT before the commit introducing this [license split](./LICENSE) retain their original MIT terms. The split applies from that commit onward.

For commercial hardware licensing, contact [yuaxi0806@gmail.com](mailto:yuaxi0806@gmail.com).

## 9. GitHub Star History

<a href="https://www.star-history.com/#YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;Date">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date&amp;theme=dark">
    <img src="https://api.star-history.com/svg?repos=YUAXI/HomeAssistant-PWM-Fan-Controlx4&amp;type=Date" alt="Cumulative GitHub stars over time">
  </picture>
</a>
