# ItemListExporter.OpenMod

![Game](https://img.shields.io/badge/Game-Unturned-2ea44f?style=flat-square)
![Framework](https://img.shields.io/badge/Framework-OpenMod%203.8%2B-38bdf8?style=flat-square)
![Category](https://img.shields.io/badge/Category-Utility%20%2F%20Admin%20Plugin-c084fc?style=flat-square)

**Tags:** `OpenMod` · `OpenMod Plugin` · `Unturned` · `Workshop Item IDs` · `U3DS`

A lightweight **OpenMod** plugin for **Unturned** dedicated servers that automatically exports every loaded item (Vanilla + Steam Workshop mods) into easy-to-read files and an interactive web catalog.

---

## What Does It Do?

Running a modded Unturned server makes it hard to keep track of hundreds or thousands of custom Steam Workshop item IDs. **ItemListExporter.OpenMod** solves this automatically:

1. **Waits for all mods to load:** Once your server finishes hosting the map and Steam Workshop items (`UnturnedServerHostedEvent`), it captures a fast in-memory snapshot of every loaded item asset on the main thread.
2. **Generates clean reference lists:** Writes a simple `ID - Item Name` text file (`items.txt`), a full spreadsheet file (`items.csv`), a loaded Workshop mod summary (`workshop_mods.txt`), and a searchable offline web catalog (`items.html`).
3. **Optional Discord delivery:** Can post summary and Workshop mod embeds directly to your Discord channel via webhook.
4. **Stays out of your way:** Processes everything off the main server thread and automatically unloads itself after exporting (`autoUnloadAfterExport: true`) so it uses zero resources while players are playing.

---

## Download

- Click **[Releases](https://github.com/NasivaTR/ItemListExporter.OpenMod/releases/latest)** on GitHub (or open the **[release/](./release)** folder) to download **`ItemListExporter.OpenMod.dll`** or **`ItemListExporter.OpenMod-v1.0.0.zip`**.
- Only the single `ItemListExporter.OpenMod.dll` file is needed — no extra libraries required.

---

## Features

- **Native OpenMod Architecture:** Uses OpenMod's `IConfiguration` (`config.yaml`), `IStringLocalizer` (`translations.yaml`), `UniTask` thread switching, and `UnturnedCommand`.
- **Silent Mode:** Keeps your server console completely clean (`silentMode: true`).
- **Four Clean Outputs (`OpenMod/plugins/ItemListExporter.OpenMod/Exports/`):**
  - `items.txt` — Simple `ID - Item Name` list.
  - `items.csv` — Spreadsheet format (`ID,GUID,AssetName,Name,Type,Rarity,Slot,SizeX,SizeY,MaxAmount,Useable,Origin,WorkshopFileId,Description`).
  - `workshop_mods.txt` — List of loaded Steam Workshop mods, item counts, Workshop IDs, and Steam links.
  - `items.html` — Modern dark-mode catalog you can open in any browser:
    - **Basic / Advanced Mode Toggle:** Switch between a compact ID list (`Basic`) and full item specs (`Advanced`) showing **GUIDs**, internal **Asset Names**, **Slots**, **Max Stack**, **Flags**, and a full **Details** inspector modal.
    - **ID List** tab with live search (by ID, GUID, asset name, item name, or mod), custom dark filters, sorting, and one-click `/give <id>` / GUID copy.
    - **Loaded Workshop Mods** tab with Steam links on mod names (hover to preview URL), copyable Workshop IDs on the right, and click-to-filter mod cards.
- **Discord Webhook Embeds:** Paste your Discord webhook URL and set `enableWebhook: true` to receive summary and Workshop mod embeds automatically (safe 6-second timeout so blocked networks never freeze your server).

---

## Installation

### Option 1: OpenMod Console (Recommended)

Run the following command in your server console or RCon:

```text
openmod install ItemListExporter.OpenMod
```

*(You can also use the short alias `om install ItemListExporter.OpenMod`, then run `openmod reload` or restart your server.)*

### Option 2: Manual Installation

1. Download **`ItemListExporter.OpenMod.dll`** from the **[Releases](https://github.com/NasivaTR/ItemListExporter.OpenMod/releases/latest)** page (or [`release/`](./release)).
2. Place it inside your OpenMod plugins folder:
   ```text
   U3DS/Servers/<YourServer>/OpenMod/plugins/ItemListExporter.OpenMod.dll
   ```
3. Start your server (or run `openmod reload`).
4. Find your exported files in:
   ```text
   U3DS/Servers/<YourServer>/OpenMod/plugins/ItemListExporter.OpenMod/Exports/
   ```

---

## Commands & Permissions

| Command | Aliases | Permission | Description |
| --- | --- | --- | --- |
| `/exportitems` | `/exportitem`, `/dumpitems` | `ItemListExporter.OpenMod:commands.exportitems` | Manually re-runs the export (available when `autoUnloadAfterExport` is `false` or after `openmod reload`). |
| `/exportitems nowebhook` | — | `ItemListExporter.OpenMod:commands.exportitems` | Runs the export without sending a Discord webhook. |

---

## Configuration (`config.yaml`)

| Option | Default | Description |
| --- | --- | --- |
| `silentMode` | `true` | Hides normal console logs (`true` = silent). |
| `exportOnStartup` | `true` | Automatically exports after server and Workshop mods finish loading. |
| `autoUnloadAfterExport` | `true` | Automatically unloads the plugin after the startup export finishes. |
| `exportTxt` | `true` | Creates `items.txt` (`ID - Item Name`). |
| `exportCsv` | `true` | Creates `items.csv`. |
| `exportHtml` | `true` | Creates `items.html`. |
| `exportWorkshopList` | `true` | Creates `workshop_mods.txt`. |
| `sortBy` | `Id` | Sort items by `Id` or `Name`. |
| `enableWebhook` | `false` | Enables Discord webhook embeds after export (`true`/`false`). |
| `webhookUrl` | `""` | Your Discord webhook URL. |

---

## Support & Contact

- **Discord:** `nasiva`
- **Source & Issues:** [GitHub Repository](https://github.com/NasivaTR/ItemListExporter.OpenMod)

## License & Disclaimer

Licensed under the **[MIT License](./LICENSE)**. Provided **"as is"**, without warranty or liability of any kind.
