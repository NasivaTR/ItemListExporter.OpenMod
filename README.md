# 📦 ItemListExporter.OpenMod

**Export every vanilla and Workshop item on your server to TXT, CSV and a searchable HTML catalog.**

![OpenMod](https://img.shields.io/badge/OpenMod-3.8%2B-7c3aed?style=for-the-badge) [![NuGet](https://img.shields.io/nuget/v/ItemListExporter.OpenMod?style=for-the-badge&color=16a34a)](https://www.nuget.org/packages/ItemListExporter.OpenMod) [![License](https://img.shields.io/badge/License-MIT-64748b?style=for-the-badge)](https://github.com/NasivaTR/ItemListExporter.OpenMod/blob/main/LICENSE)

[**⬇️ Download**](https://github.com/NasivaTR/ItemListExporter.OpenMod/releases/latest) · [RocketMod version](https://github.com/NasivaTR/ItemListExporter)

## ✨ Features

- Runs by itself after the server and Workshop mods finish loading, then unloads.
- `items.txt`, `items.csv`, `workshop_mods.txt` and a dark-mode `items.html` catalog.
- Catalog with live search, filters, Basic / Advanced view, ID, GUID and `/give` copy buttons.
- Optional Discord webhook summary.

## ⚡ Setup

```text
openmod install ItemListExporter.OpenMod
openmod reload
```

Settings are created in `OpenMod/plugins/ItemListExporter.OpenMod/`. Manual install: put the DLL files from [Releases](https://github.com/NasivaTR/ItemListExporter.OpenMod/releases/latest) into `OpenMod/plugins/`.

## 🎮 Commands

| Command | Permission | What it does |
| --- | --- | --- |
| `/exportitems` | `ItemListExporter.OpenMod:commands.exportitems` | Runs the export again (`/exportitem`, `/dumpitems`). |
| `/exportitems nowebhook` | `ItemListExporter.OpenMod:commands.exportitems` | Exports without sending the webhook. |

Permission example:

```yaml
# Staff only
- ItemListExporter.OpenMod:commands.exportitems
```

## ⚙️ Configuration

`config.yaml`

```yaml
# Print startup and diagnostic logs
debugMode: false
# Export once the server has loaded
exportOnStartup: true
# Unload after the startup export
autoUnloadAfterExport: true
# items.txt
exportTxt: true
# items.csv
exportCsv: true
# items.html
exportHtml: true
# workshop_mods.txt
exportWorkshopList: true
# Id or Name
sortBy: Id
# Send a Discord summary
enableWebhook: false
# Discord webhook URL
webhookUrl: ""
```

## 💬 Translations

`translations.yaml`

```yaml
commands:
  exportitems:
    started: "Exporting item list..."
    success: "Exported {Total} items ({Vanilla} vanilla, {Workshop} workshop)."
    already_running: "An export is already in progress."
    failed: "Export failed: {Error}"
```

## 📌 Good to Know

- Files are written to `OpenMod/plugins/ItemListExporter.OpenMod/Exports/`.
- To use `/exportitems`, set `autoUnloadAfterExport` to `false`.

## 🤝 Support & Contact

Discord: `nasiva` · [Report an issue](https://github.com/NasivaTR/ItemListExporter.OpenMod/issues)

MIT licensed, provided "as is" without warranty.
