# GitHub Wiki source and publishing guide

**English** · [简体中文](./README.zh.md)

The English pages in [en/](./en/) describe the English firmware. The Chinese pages in [zh/](./zh/) cover the Chinese firmware. Update the English page first and mirror the change in Chinese. The two README files in this directory are for contributors and stay out of the published Wiki.

## Page index

| Topic | English | Chinese |
|---|---|---|
| Home | [Home-EN.md](./en/Home-EN.md) | [Home.md](./zh/Home.md) |
| Getting Started | [Getting-Started-EN.md](./en/Getting-Started-EN.md) | [Getting-Started.md](./zh/Getting-Started.md) |
| Firmware | [Firmware-EN.md](./en/Firmware-EN.md) | [Firmware.md](./zh/Firmware.md) |
| Entities | [Entities-EN.md](./en/Entities-EN.md) | [Entities.md](./zh/Entities.md) |
| Temperature Control | [Temperature-Control-EN.md](./en/Temperature-Control-EN.md) | [Temperature-Control.md](./zh/Temperature-Control.md) |
| Radar | [Radar-EN.md](./en/Radar-EN.md) | [Radar.md](./zh/Radar.md) |
| HTTP API | [HTTP-API-EN.md](./en/HTTP-API-EN.md) | [HTTP-API.md](./zh/HTTP-API.md) |
| FanControl | [FanControl-EN.md](./en/FanControl-EN.md) | [FanControl.md](./zh/FanControl.md) |
| Home Assistant | [Home-Assistant-EN.md](./en/Home-Assistant-EN.md) | [Home-Assistant.md](./zh/Home-Assistant.md) |
| Hardware | [Hardware-EN.md](./en/Hardware-EN.md) | [Hardware.md](./zh/Hardware.md) |
| Troubleshooting | [Troubleshooting-EN.md](./en/Troubleshooting-EN.md) | [Troubleshooting.md](./zh/Troubleshooting.md) |
| FAQ | [FAQ-EN.md](./en/FAQ-EN.md) | [FAQ.md](./zh/FAQ.md) |
| Development | [Development-EN.md](./en/Development-EN.md) | [Development.md](./zh/Development.md) |
| Changelog | [Changelog-EN.md](./en/Changelog-EN.md) | [Changelog.md](./zh/Changelog.md) |
| Sidebar | [_Sidebar.md](./en/_Sidebar.md) | [_Sidebar.md](./zh/_Sidebar.md) |

## Edit a page

- Use `Page-EN.md` in English and `Page.md` in Chinese. GitHub Wiki publishes both languages in a single directory. The publishing scripts merge the two `_Sidebar.md` files with a horizontal rule.
- Put a language switch below the title. Follow [Home-EN.md](./en/Home-EN.md) and [Home.md](./zh/Home.md). Add new pages to both home navigation tables and both sidebars.
- Link to Wiki pages by name, as in `[Firmware](Firmware-EN)`. Check anchors after editing headings. Local Markdown previews may leave these links unresolved.
- Use absolute image URLs such as `https://raw.githubusercontent.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/master/docs/images/hardware/controller-board.jpg`. Adjust the owner and branch for a fork.
- Match entity names, API paths, option values and Home Assistant IDs to the documented firmware. For example, `Fan 1` in `firmware/en/` corresponds to `风扇 1` in `firmware/zh/`. Preserve commands, identifiers, GPIO numbers and component codes.

## Preview and verify

Run the commands from the repository root. Preview a page in VS Code with Ctrl+Shift+V or run `grip docs/wiki/en/Home-EN.md` with Grip installed.

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\sync-wiki.ps1 -OutputDir .\out\wiki
python scripts/check-wiki-links.py
```

```bash
bash scripts/sync-wiki.sh --output ./out/wiki
python3 scripts/check-wiki-links.py
```

Preview mode creates a flat directory locally. Review missing translation and link warnings. The Python checker looks for missing pages, invalid cross-page anchors and duplicate headings. Run it on both languages together so language switches resolve. A successful check exits with code 0.

## Publish the Wiki

The Wiki uses its own Git repository. On first use, open the [project Wiki](https://github.com/YUAXI/HomeAssistant-PWM-Fan-Controlx4/wiki), select **Create the first page** and save a placeholder Home page. Review any edits made directly on the Wiki before publishing, because the scripts replace the published Markdown files.

Run one of these commands after checking the preview. The script clones or updates the Wiki, copies the pages, commits and pushes.

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\sync-wiki.ps1
```

```bash
bash scripts/sync-wiki.sh
```

| Option | PowerShell | Bash |
|---|---|---|
| Commit locally without pushing | `-NoPush` | `--no-push` |
| Select a fork's Wiki repository | `-WikiRepo <url>` | `--repo <url>` |

For manual publication, clone the project's `.wiki.git` repository, copy the preview files including the merged sidebar into its root, review the diff, then commit and push there. For optional automation, use a manually triggered workflow with a credential that can write to the Wiki. Keep the credential in an Actions secret such as `WIKI_TOKEN`.
