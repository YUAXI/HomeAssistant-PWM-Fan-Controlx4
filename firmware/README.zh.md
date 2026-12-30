# 固件

[English](./README.md) · **简体中文**

2026-11-12 之后售出的控制器使用双核设计。当前发布 v2.0 双核固件，v1.0 和 v2.0 单核配置已归档。

## 语言

[英文版](./en/)是默认版本，[中文版](./zh/)使用中文实体名。两版的引脚、逻辑和节点名 `esp32pwm22810` 相同。实体名不同，例如 `Fan 1` 和 `风扇 1`，对应的 Home Assistant 实体 ID 和 HTTP API 路径也会变化。

## 当前版本

| 版本 | CPU | 目录 | 配置 | 发布名称 |
|:--------|:---:|:-------|:-------|:-----------------|
| v2.0 Basic | 双核 | `en/v2.0/dual-core/basic/` · `zh/v2.0/dual-core/basic/` | `config.yaml` | `v2.0-basic-en` · `v2.0-basic-zh` |
| v2.0 DS18B20 | 双核 | `en/v2.0/dual-core/ds18b20/` · `zh/v2.0/dual-core/ds18b20/` | `config.yaml` | `v2.0-ds18b20-en` · `v2.0-ds18b20-zh` |
| v2.0 DS18B20 + radar | 双核 | `en/v2.0/dual-core/ds18b20-radar/` · `zh/v2.0/dual-core/ds18b20-radar/` | `config.yaml` | `v2.0-ds18b20-radar-en` · `v2.0-ds18b20-radar-zh` |

所有当前版本均使用 ESP32 DevKit 和 ESP-IDF，FreeRTOS 在双核上运行。配置启用了 `name_add_mac_suffix: true`，多台设备可以使用同一个固件，各自的名称会带上 MAC 地址后缀。

## 归档版本

归档配置不再参与自动构建和发布，需要从源码编译。单核 v2.0 配置使用 `CONFIG_FREERTOS_UNICORE: "y"`，让 FreeRTOS 在一个核心上运行。

| 版本 | CPU | 目录 | 说明 |
|:--------|:---:|:-------|:------|
| v1.0 双核 | 双核 | `en/archive/v1.0/dual-core/` · `zh/archive/v1.0/dual-core/` | v1.0 归档 |
| v1.0 单核 | 单核 | `en/archive/v1.0/single-core/` · `zh/archive/v1.0/single-core/` | v1.0 归档 |
| v2.0 Basic （单核） | 单核 | `en/archive/v2.0/single-core/basic/` · `zh/archive/v2.0/single-core/basic/` | 2026-11-12 前发货的 v2.0 主板 |
| v2.0 DS18B20 （单核） | 单核 | `en/archive/v2.0/single-core/ds18b20/` · `zh/archive/v2.0/single-core/ds18b20/` | 同上 |
| v2.0 DS18B20 + radar （单核） | 单核 | `en/archive/v2.0/single-core/ds18b20-radar/` · `zh/archive/v2.0/single-core/ds18b20-radar/` | 同上 |

**单核主板无法启动双核固件。** 请根据主板版本选择对应的单核归档配置。双核主板可以运行单核固件，但会闲置一个核心。

## 编译

在仓库根目录执行以下命令。

```bash
pip install esphome

# 英文版 v2.0 DS18B20 双核（默认）
esphome config  firmware/en/v2.0/dual-core/ds18b20/config.yaml
esphome compile firmware/en/v2.0/dual-core/ds18b20/config.yaml

# 对应中文版
esphome compile firmware/zh/v2.0/dual-core/ds18b20/config.yaml

# 归档版本，仅用于旧主板
esphome compile firmware/en/archive/v2.0/single-core/ds18b20/config.yaml
esphome compile firmware/en/archive/v1.0/dual-core/config.yaml
```

构建输出位于 `<配置目录>/.esphome/build/esp32pwm22810/.pioenvs/esp32pwm22810/`。

| 文件 | 用途 |
|---|---|
| `firmware.bin` | 常规镜像，写入 `0x10000` 或用于 OTA |
| `firmware.factory.bin` | 首次烧录或恢复，写入 `0x0` |
| `firmware.ota.bin` | 仅供 ESPHome Dashboard 或 `esphome upload` 进行 OTA 升级 |

Git 忽略 `.esphome/` 和本地 `dist/` 目录。[GitHub Actions 工作流](../.github/workflows/build.yml)并行构建三个功能版本的中英文固件，共六个构建，并按日期发布。
