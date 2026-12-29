# Firmware selection and downloads

[← Home](Home-EN) · [中文](Firmware) · **English**

[Download from Releases](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases) · [First USB flash](Getting-Started-EN#23-flashing-the-firmware) · [Upgrade or roll back](#upgrading-and-rolling-back)

## How to decide what to flash

If your controller already has the features you need, [set up Wi-Fi](Getting-Started-EN#22-first-time-wi-fi-setup) and skip flashing.

**Identify the hardware first.** Current releases target dual-core v2.0 boards. Finished units sold after 2026-11-12 use this design. For earlier units, confirm the board revision and core count before flashing. [v1.0 and single-core boards need archived builds](#archived-builds).

## Version matrix

All three builds support four independently switched PWM outputs, RPM feedback, Web, Home Assistant, [FanControl](FanControl-EN), HTTP API and Bluetooth proxy.

| Choose this build | Use it for |
|---|---|
| **Basic** | Manual control or a curve from a PC or Home Assistant. No local probe required. |
| **DS18B20** | Basic features plus [onboard temperature curves](Temperature-Control-EN) with up to four probes. |
| **DS18B20 + Radar** | Probe control plus [LD2402G presence and distance readings](Radar-EN). |

## Languages

Choose `-en` for English entity names (`Fan 1`, `Temp A`) or `-zh` for Chinese names (`风扇 1`, `温度 A`). The hardware and control logic are identical. If you change languages, check Home Assistant entity IDs, HTTP paths and the FanControl `Language` setting.

## Release artifacts

In [Releases](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/releases), choose the build prefix, then the suffix for the installation method.

| English build | Filename prefix |
|---|---|
| Basic | `v2.0-basic-en` |
| DS18B20 | `v2.0-ds18b20-en` |
| DS18B20 + Radar | `v2.0-ds18b20-radar-en` |

| Task | Suffix |
|---|---|
| First USB flash or recovery, including bootloader and partition table | `.firmware.factory.bin` |
| Wireless update with a compatible OTA tool | `.firmware.ota.bin` |
| Application partition only, for manual flashing with a known partition layout | `.firmware.bin` |

**Example.** For the first USB installation of English probe firmware, choose `v2.0-ds18b20-en.firmware.factory.bin`. [Follow the USB guide](Getting-Started-EN#23-flashing-the-firmware).

## Upgrading and rolling back

1. Record the board IP, build, language, probe assignments and speed limits. Save a compatible previous build.
2. Keep power stable. For a local YAML build, compile first, then run `esphome upload <config.yaml> --device <board-ip>`. This command uploads your compiled build. For a downloaded binary, use a compatible OTA tool or [USB flashing](Getting-Started-EN#23-flashing-the-firmware).
3. After rebooting, check each fan’s RPM and temperature source. To roll back, repeat with the earlier compatible build. If the board is unreachable, [check OTA and serial recovery](Troubleshooting-EN#ota-fails).

The default web panel has no firmware uploader. The stock OTA password is in the matching YAML file under `ota`. Use your own value if you changed it.

## Archived builds

A **single-core board cannot boot dual-core firmware**. The current release workflow skips these configurations. Open the matching directory, then use its `config.yaml` in the build commands below.

| Board | English configuration |
|---|---|
| v1.0 | [Dual-core](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/en/archive/v1.0/dual-core/) · [Single-core](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/en/archive/v1.0/single-core/) |
| v2.0 single-core | [Basic](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/en/archive/v2.0/single-core/basic/) · [DS18B20](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/en/archive/v2.0/single-core/ds18b20/) · [Radar](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/firmware/en/archive/v2.0/single-core/ds18b20-radar/) |

## Custom compilation

Run these commands from the repository root. The example uses dual-core v2.0 DS18B20 firmware. Replace the path throughout for another board or build. Choose the USB serial port when prompted.

```bash
python -m pip install esphome
esphome config firmware/en/v2.0/dual-core/ds18b20/config.yaml
esphome compile firmware/en/v2.0/dual-core/ds18b20/config.yaml
esphome upload firmware/en/v2.0/dual-core/ds18b20/config.yaml
```

<details>
<summary>Customize Wi-Fi, credentials, names or sensors in YAML</summary>

### Pre-setting Wi-Fi (skip provisioning)

```yaml
wifi:
  ssid: "your-ssid"
  password: "your-password"
  ap:                       # keep the AP as a fallback
    ssid: "ESP32-Fan-22810"
    password: ""
```

### Changing the API key and OTA password

```yaml
api:
  encryption:
    key: "paste your own 32-byte base64 key"
ota:
  - platform: esphome
    password: "paste your own password"
```

> If you change the API key, update the key in Home Assistant too. To generate a key, run `openssl rand -base64 32`.

### Changing entity names

```yaml
fan:
  - platform: speed
    output: fan1_pwm
    name: "Rack Fan 1"      # change this
```

Mind the knock-on effects:

1. The `entity_id` in HA changes with it (e.g. `fan.esp32_pwm_22810_a1b2c3_rack_fan_1`), so automations and dashboards that reference it need updating too;
2. The HTTP API URL paths change as well (see [HTTP API](HTTP-API-EN));
3. With `name_add_mac_suffix: true` the device-name suffix is unaffected, so multiple devices still don't collide.

> **Entity naming guidance**: the English firmware now ships with ASCII names (`Fan 1`, `Fan 1 RPM`, `Temp A`, `Uptime` …), which is the recommended convention — HTTP API paths then only need spaces encoded as `%20`. The Chinese edition (`firmware/zh/`) deliberately keeps the original Chinese names for backward compatibility, so its paths must be fully percent-encoded. Keep names ASCII if you write your own config, and do not mix the two naming schemes on one device if scripts depend on the paths.

### Giving each device its own name

```yaml
substitutions:
  device_name: fanctrl-01

esphome:
  name: ${device_name}
  name_add_mac_suffix: false
```

With the suffix enabled, `name` may be at most 24 characters (the ESPHome hostname limit is 31, of which the suffix takes 7) and `esp32pwm22810` is far below the limit.

### Adding your own sensors

For an I²C temperature and humidity sensor, add the bus and append the sensor entry to the existing `sensor` list.

```yaml
i2c:
  sda: GPIO27
  scl: GPIO2      # GPIO2 is a strapping pin, make sure it is not pulled low at boot

sensor:
  - platform: sht3xd
    temperature:
      name: "Rack Temperature"
    humidity:
      name: "Rack Humidity"
    update_interval: 30s
```

> Before you start, make sure the target pin is not already taken by the fans: GPIO16–19 (PWM), GPIO32/33/25/26 (RPM), GPIO21/22/23/13 (power switches), GPIO14 (1-Wire), GPIO4/5 (radar serial). The full table is in [Hardware](Hardware-EN#gpio-assignments).

</details>

## CI build flow

The [release workflow](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/blob/master/.github/workflows/build.yml) builds three variants in two languages on pushes to `master` or a manual run. It checks all six application images and publishes a dated release. Runs on the same day update the same tag. [Configuration paths](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/blob/master/firmware/README.md) · [Development guide](Development-EN)
