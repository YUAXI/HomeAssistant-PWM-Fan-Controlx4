# Quick start

[← Home](Home-EN) · [中文](Getting-Started) · **English**

**Goal** — change the speed of one fan from your browser and verify its RPM.

| Your board | Start here |
|---|---|
| Firmware already installed | [Connect power](#21-unboxing-and-power) and [join Wi-Fi](#22-first-time-wi-fi-setup). Skip flashing. |
| Blank board or firmware recovery | [Choose firmware](Firmware-EN), then [flash over USB](#23-flashing-the-firmware). |
| Already online | [Test a fan](#25-web-control-panel) or [upgrade firmware](Firmware-EN#upgrading-and-rolling-back). |

## 2.1 Unboxing and power

1. With power disconnected, plug one 4-pin 12 V PWM fan into **FAN1**. Leave the other channels empty for the first test.
2. Connect a **12 V DC** supply to the 5.5 × 2.5 mm jack. Allow at least 2 A and headroom above the combined fan current. USB-C is for flashing and debugging only.
3. The fans can stay off at startup. Check for the setup hotspot before troubleshooting the fan.

<details>
<summary>See the test wiring and board connectors</summary>

![Controller wired to a fan for testing](https://raw.githubusercontent.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/master/docs/images/hardware/fan-test-setup.jpg)

[Board layout and pin assignments](Hardware-EN)

</details>

## 2.2 First-time Wi-Fi setup

1. Join the open Wi-Fi network `ESP32-Fan-22810` from your phone or computer. Stay connected if the phone warns that there is no internet.
2. Open `http://192.168.4.1`. Select your Wi-Fi network, enter its password and save.
3. Once the board reconnects, join the same network and find the controller in your router’s client list. Look for a name such as `esp32pwm22810-a1b2c3`.
4. Open the board’s **new IP address** in your browser. [Test a fan](#25-web-control-panel) before connecting another controller.

The setup address only works on the hotspot. If the hotspot does not appear, check whether the board is already on your network. [Troubleshoot Wi-Fi](Troubleshooting-EN#provisioning-fails--cannot-join-wi-fi)

## 2.3 Flashing the firmware

### Choose the firmware first

Skip this section if the web panel already works and you have the features you need. Check the [board revision and firmware filenames](Firmware-EN) before downloading a `.firmware.factory.bin` image. A single-core board cannot boot a dual-core build.

1. Use a USB-C data cable to connect the board to a computer. Open [ESPHome Web](https://web.esphome.io/) in Chrome or Edge.
2. Select **Connect**, then the CH340 serial port for this board.
3. Choose **Install** and select the matching factory image. Keep the connection in place until writing finishes.
4. Once the board restarts, [connect the fan and DC supply](#21-unboxing-and-power) and [configure Wi-Fi](#22-first-time-wi-fi-setup).

<details>
<summary>Alternative for a blank board — esptool</summary>

This example uses the English Basic build on a dual-core v2.0 board. Substitute your serial port and factory image.

```bash
python -m pip install esptool
python -m esptool --chip esp32 --port COM5 --baud 460800 write_flash 0x0 v2.0-basic-en.firmware.factory.bin
```

For Linux or macOS, use a port such as `/dev/ttyUSB0` or `/dev/cu.usbserial-…`. If the connection is unreliable, try `115200` baud. [Serial and flashing problems](Troubleshooting-EN#serial-port-not-recognized--flashing-fails)

</details>

[Build from YAML](Firmware-EN#custom-compilation) · [Update over Wi-Fi](Firmware-EN#upgrading-and-rolling-back)

## 2.4 Adding it to Home Assistant

In **Settings → Devices & services**, add **ESPHome**. Select the discovered board or enter its IP address. The [integration guide](Home-Assistant-EN#adding-the-device) includes the stock API key and a device screenshot. You can skip this step if you use the browser or [FanControl for Windows](FanControl-EN).

## 2.5 Web control panel

Open `http://<board-ip>/` from a device on the same trusted LAN. The default panel and HTTP API do not require a password.

1. On a sensor build, note the current **F1-Src** setting and select **Unbound**. Pause any other software controlling FAN1. Basic has no source selector.
2. Turn **Fan 1** on, set it to **50%** and allow a few seconds for **Fan 1 RPM** to update.
3. Verify the fan turns and the reading is above zero. [Fan stopped](Troubleshooting-EN#fan-does-not-spin) · [RPM stays at zero](Troubleshooting-EN#rpm-is-0-or-jumps-around)
4. Restore the previous probe assignment for [local temperature control](Temperature-Control-EN), or leave the channel unbound for manual control.

## 2.6 Connecting several devices at once

You can reuse one compatible build. With `name_add_mac_suffix: true`, the final six hexadecimal digits of the MAC identify each board. Match the suffix in your router, browser and Home Assistant before assigning a curve.

| Example | Name or address |
|---|---|
| Home Assistant | `ESP32 PWM 22810 a1b2c3` |
| mDNS, if supported | `http://esp32pwm22810-a1b2c3.local/` |

[Resolve duplicate devices](Troubleshooting-EN#duplicate-entities--devices-overwriting-each-other) · [Customize names](Firmware-EN#custom-compilation)

### Factory reset with BOOT

**This clears saved Wi-Fi credentials, fan states and local settings.** On supported dual-core v2.0 builds, wait for normal startup, hold **BOOT** for at least 10 seconds and release it. Keep power connected. When the board restarts, [configure Wi-Fi again](#22-first-time-wi-fi-setup).

Pressing RES (RST) while holding BOOT enters download mode. For a normal restart, press RES alone.
