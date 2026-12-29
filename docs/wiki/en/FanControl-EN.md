# FanControl for Windows

[← Home](Home-EN) · [中文](FanControl) · **English**

[Download FanControl.ESPHome.zip](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) · [Source and tests](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/tree/master/fancontrol) · [FanControl for Windows](https://github.com/Rem0o/FanControl.Releases)

Use a CPU or GPU curve to control each of the four PWM channels over your LAN. FanControl pairs each control with its RPM sensor. The plugin talks directly to the board through its [HTTP API](HTTP-API-EN). Home Assistant can stay connected for monitoring.

> **Before assigning a curve**, read [how to restore control after a disconnect](#recover-after-a-disconnect). A fan can remain at its last output, including off, if the PC crashes.

[Install](#install) · [Configure](#choose-the-settings-for-your-firmware) · [Assign a curve](#set-a-curve-and-release-control) · [Verify the ZIP](#verify-the-download)

## Install

1. Check that you can open the controller's web panel from the Windows PC. Use a trusted LAN because the stock HTTP interface requires no password. The plugin was tested with FanControl V291 (.NET 10) and v2.0 firmware.
2. Exit FanControl from the system tray. Extract the ZIP. Copy `FanControl.ESPHome.dll` into the application's `Plugins` folder. Keep the host's own `FanControl.Plugins.dll` in place.
3. Copy `FanControl.ESPHome.example.json` into `Configurations` and rename the copy to `FanControl.ESPHome.json`. Keep your existing `userConfig.json`.
4. Set the board address, firmware language and sensor options as shown below. Restart FanControl. Check **Settings → Plugins** for **ESPHome PWM x4**. Refresh sensor detection if necessary.

## Choose the settings for your firmware

The ZIP includes an example for Chinese sensor firmware. The example below uses English sensor firmware. Replace the IP. **For Basic, set both options to `false` before starting FanControl.**

```json
{
  "Devices": [
    {
      "Name": "ESP32 PWM",
      "Host": "192.0.2.1",
      "Port": 80,
      "Language": "en",
      "TemperatureSensors": true,
      "ManageBindings": true
    }
  ]
}
```

| Setting | Choose a value |
|---|---|
| `TemperatureSensors` | `false` for Basic. Use `true` on DS18B20 and radar builds to read Temp A–D. |
| `ManageBindings` | `false` for Basic or manual handover. Set `true` only to let the plugin unbind a channel automatically. |

All [three builds](Firmware-EN) provide four RPM readings.

Use `en` or `zh` according to the board's entity names. Enter a bare IP or hostname in `Host`. For multiple controllers, add one object per board to `Devices` with distinct names and addresses. Reserve each IP in DHCP to keep the channel identifiers stable.

## Set a curve and release control

- Confirm the channel number and RPM first. Choose a CPU or GPU sensor for a curve and assign it to the intended channel. Starting calibration can stop fans. A 0% command cuts power, while 1–100% selects a PWM step. RPM updates about every four seconds and temperatures every five seconds. A disconnected probe is unavailable.
- With `ManageBindings` enabled, the first command saves the previous output and source in memory, selects `Unbound` on that channel and verifies the change. With it disabled or omitted, channels with a bound temperature source reject writes. Avoid conflicting [Home Assistant automations](Home-Assistant-EN).
- Disabling control or exiting normally attempts to restore the previous output and binding. Verify the result on the web panel before uninstalling. To uninstall, exit FanControl and remove the plugin DLL.

## Recover after a disconnect

**The board remembers the unbound setting.** A crash or connection loss may leave a fan at its last output, including off. The plugin retries connections while running. There is no board-side watchdog for PC control. After an abnormal exit, check each fan and restore the desired temperature sources under F1-Src through F4-Src on the board. Verify actual RPM and [local control](Temperature-Control-EN).

If the board restarts about every 15 minutes without Home Assistant, check [ESPHome's native API timeout](https://esphome.io/components/api/). HTTP requests do not count as a native API connection. For HTTP-only deployments, you can add `reboot_timeout: 0s` under the existing `api:` block, keep its encryption settings and rebuild the firmware.

## Verify the download

Run `Get-FileHash .\FanControl.ESPHome.zip -Algorithm SHA256` in the download folder. The SHA-256 for the 2026-12-27 package is `258fe68a56fd57c5e7b2c73180955756c31d581e54cf442e9a9dd51f6351ba36`.
