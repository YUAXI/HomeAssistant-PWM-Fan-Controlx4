# FanControl.ESPHome

**English** · [简体中文](./README.zh.md)

[Download ZIP](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/raw/refs/heads/master/fancontrol/downloads/FanControl.ESPHome.zip) · [Wiki English](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki/FanControl-EN)

The plugin provides four PWM controls with paired RPM sensors and optional DS18B20 temperatures over ESPHome HTTP. It targets the .NET 10 build of FanControl V291 and the project's English and Chinese v2.0 firmware.

## Installation and setup

1. Exit FanControl from the tray. Place `FanControl.ESPHome.dll` in `Plugins` and copy `FanControl.ESPHome.example.json` to `Configurations/FanControl.ESPHome.json` under the FanControl installation. Keep the original host DLL and user profile.
2. Use one entry per board in `Devices`. Set `Name` to a display prefix, `Host` to a stable IP or hostname without a URL scheme, `Port` to 80 and `Language` to the firmware language (`en` or `zh`). Set `TemperatureSensors` to false for Basic and true for either DS18B20 build.
3. Restart and check Settings → Plugins for **ESPHome PWM x4**. Refresh sensors if needed. Verify channel numbers before assigning a curve. Calibration can stop fans. Zero cuts power, positive values use steps 1–100. Expect RPM every four seconds and probe readings every five seconds.
4. With `ManageBindings` enabled, the first command temporarily unbinds that channel's temperature source. Disabling control or exiting normally attempts to restore its previous output and binding. With this setting omitted or false, bound channels reject writes. Avoid competing HA automations.

Before uninstalling, disable all ESP32 controls and confirm that the board has restored its previous settings. Exit FanControl before removing the plugin DLL. If readings are missing, check the IP address, firmware language, device web page and FanControl logs. Changing the host or port changes the channel IDs, so check your curve assignments afterwards.

## Connection loss

**Loss of control** — The firmware persists unbound sources. A crash or connection loss can leave fans at the last speed, including off. There is no device-side watchdog. Check the web panel and restore bindings manually after abnormal termination. Keep independent protection for essential cooling. Only use on a trusted LAN with unauthenticated HTTP. Without a connected native API client, consider setting `reboot_timeout: 0s` under the firmware's existing `api:` block to disable the default 15-minute API reboot.

## Build and test

Use the .NET 10 SDK and a local FanControl installation. From the repository root in PowerShell, pass the directory containing `FanControl.Plugins.dll`. The script runs loopback tests and creates `dist/FanControl.ESPHome.zip` without contacting your board.

```powershell
./fancontrol/build.ps1 -FanControlDir 'C:\FanControl'
```

Optional read-only diagnostic for a Chinese DS18B20 board after building:

```powershell
dotnet ./fancontrol/tests/bin/Release/net10.0/Tests.dll --read 192.0.2.1
```

The diagnostic writes only its own test configuration under the test output directory. Replace the example IP with the actual board address. The separate `--test-first-fan` mode physically runs fan 1 at 50% for about nine seconds and should only be used on a supervised test bench with that fan initially off.
