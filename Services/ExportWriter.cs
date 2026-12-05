using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using ItemListExporter.OpenMod.Models;

namespace ItemListExporter.OpenMod.Services
{
    public static class ExportWriter
    {
        private static readonly string HtmlTemplate = LoadEmbeddedTemplate();

        private static string LoadEmbeddedTemplate()
        {
            Assembly asm = typeof(ExportWriter).Assembly;
            const string resourceName = "ItemListExporter.OpenMod.Resources.catalog.html";
            using Stream stream = asm.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Missing embedded template '{resourceName}'.");
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        public static void WriteAll(
            List<ItemExportRecord> items,
            ItemExportSummary summary,
            ExporterOptions options,
            string exportDirectory)
        {
            Directory.CreateDirectory(exportDirectory);

            if (options.ExportTxt)
            {
                string txtPath = Path.Combine(exportDirectory, "items.txt");
                WriteTxt(txtPath, items);
                summary.TxtPath = txtPath;
            }

            if (options.ExportCsv)
            {
                string csvPath = Path.Combine(exportDirectory, "items.csv");
                WriteCsv(csvPath, items);
                summary.CsvPath = csvPath;
            }

            if (options.ExportWorkshopList)
            {
                string wsPath = Path.Combine(exportDirectory, "workshop_mods.txt");
                WriteWorkshopList(wsPath, summary);
                summary.WorkshopListPath = wsPath;
            }

            if (options.ExportHtml)
            {
                string htmlPath = Path.Combine(exportDirectory, "items.html");
                WriteHtml(htmlPath, items, summary);
                summary.HtmlPath = htmlPath;
            }
        }

        private static void WriteTxt(string path, List<ItemExportRecord> items)
        {
            var sb = new StringBuilder(items.Count * 36);
            foreach (ItemExportRecord item in items)
            {
                sb.Append(item.Id).Append(" - ").AppendLine(item.Name);
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }

        private static void WriteCsv(string path, List<ItemExportRecord> items)
        {
            var sb = new StringBuilder(items.Count * 128);
            sb.AppendLine("ID,GUID,AssetName,Name,Type,Rarity,Slot,SizeX,SizeY,MaxAmount,Useable,Origin,WorkshopFileId,Description");

            foreach (ItemExportRecord item in items)
            {
                sb.Append(item.Id).Append(',')
                  .Append(EscapeCsv(item.Guid)).Append(',')
                  .Append(EscapeCsv(item.AssetName)).Append(',')
                  .Append(EscapeCsv(item.Name)).Append(',')
                  .Append(EscapeCsv(item.Type)).Append(',')
                  .Append(EscapeCsv(item.Rarity)).Append(',')
                  .Append(EscapeCsv(item.Slot)).Append(',')
                  .Append(item.SizeX).Append(',')
                  .Append(item.SizeY).Append(',')
                  .Append(item.MaxAmount).Append(',')
                  .Append(EscapeCsv(item.Useable)).Append(',')
                  .Append(EscapeCsv(item.OriginName)).Append(',')
                  .Append(item.WorkshopFileId).Append(',')
                  .AppendLine(EscapeCsv(item.Description));
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        private static void WriteWorkshopList(string path, ItemExportSummary summary)
        {
            var sb = new StringBuilder(1024);
            sb.AppendLine($"Server: {summary.ServerName} | Map: {summary.MapName} | {summary.ExportedAtUtc:yyyy-MM-dd HH:mm:ss} UTC");
            sb.AppendLine($"Workshop Mods: {summary.DistinctWorkshopMods} ({summary.WorkshopItems} items)");
            sb.AppendLine(new string('-', 60));

            if (summary.WorkshopMods.Count == 0)
            {
                sb.AppendLine("No Steam Workshop item mods detected.");
            }
            else
            {
                foreach (WorkshopModSummary mod in summary.WorkshopMods)
                {
                    sb.AppendLine($"{mod.WorkshopFileId} - {mod.Name} ({mod.ItemCount} items) | https://steamcommunity.com/sharedfiles/filedetails/?id={mod.WorkshopFileId}");
                }
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        }

        private static void WriteHtml(string path, List<ItemExportRecord> items, ItemExportSummary summary)
        {
            var dataJson = new StringBuilder(items.Count * 180);
            dataJson.Append('[');
            for (int i = 0; i < items.Count; i++)
            {
                if (i > 0) dataJson.Append(',');
                ItemExportRecord item = items[i];
                dataJson.Append('{')
                    .Append("\"id\":").Append(item.Id).Append(',')
                    .Append("\"g\":").Append(JsonHelper.Quote(item.Guid)).Append(',')
                    .Append("\"an\":").Append(JsonHelper.Quote(item.AssetName)).Append(',')
                    .Append("\"name\":").Append(JsonHelper.Quote(item.Name)).Append(',')
                    .Append("\"type\":").Append(JsonHelper.Quote(item.Type)).Append(',')
                    .Append("\"rarity\":").Append(JsonHelper.Quote(item.Rarity)).Append(',')
                    .Append("\"sl\":").Append(JsonHelper.Quote(item.Slot)).Append(',')
                    .Append("\"size\":").Append(JsonHelper.Quote($"{item.SizeX}x{item.SizeY}")).Append(',')
                    .Append("\"ma\":").Append(item.MaxAmount).Append(',')
                    .Append("\"cm\":").Append(item.CountMin).Append(',')
                    .Append("\"cx\":").Append(item.CountMax).Append(',')
                    .Append("\"qm\":").Append(item.QualityMin).Append(',')
                    .Append("\"qx\":").Append(item.QualityMax).Append(',')
                    .Append("\"us\":").Append(JsonHelper.Quote(item.Useable)).Append(',')
                    .Append("\"eq\":").Append(item.CanEquip ? "true" : "false").Append(',')
                    .Append("\"uw\":").Append(item.CanUseUnderwater ? "true" : "false").Append(',')
                    .Append("\"pr\":").Append(item.IsPro ? "true" : "false").Append(',')
                    .Append("\"sp\":").Append(item.MoveSpeed.ToString("0.##", CultureInfo.InvariantCulture)).Append(',')
                    .Append("\"ws\":").Append(item.IsWorkshop ? "true" : "false").Append(',')
                    .Append("\"wsId\":").Append(JsonHelper.Quote(item.WorkshopFileId.ToString())).Append(',')
                    .Append("\"origin\":").Append(JsonHelper.Quote(item.OriginName)).Append(',')
                    .Append("\"desc\":").Append(JsonHelper.Quote(item.Description))
                    .Append('}');
            }
            dataJson.Append(']');

            var modsJson = new StringBuilder(summary.WorkshopMods.Count * 72);
            modsJson.Append('[');
            for (int i = 0; i < summary.WorkshopMods.Count; i++)
            {
                if (i > 0) modsJson.Append(',');
                WorkshopModSummary mod = summary.WorkshopMods[i];
                modsJson.Append('{')
                    .Append("\"id\":").Append(JsonHelper.Quote(mod.WorkshopFileId.ToString())).Append(',')
                    .Append("\"name\":").Append(JsonHelper.Quote(mod.Name)).Append(',')
                    .Append("\"count\":").Append(mod.ItemCount)
                    .Append('}');
            }
            modsJson.Append(']');

            string html = HtmlTemplate
                .Replace("{{SERVER_NAME}}", WebUtility.HtmlEncode(summary.ServerName))
                .Replace("{{MAP_NAME}}", WebUtility.HtmlEncode(summary.MapName))
                .Replace("{{EXPORTED_AT}}", WebUtility.HtmlEncode(summary.ExportedAtUtc.ToString("yyyy-MM-dd HH:mm:ss") + " UTC"))
                .Replace("{{TOTAL_ITEMS}}", summary.TotalItems.ToString("N0"))
                .Replace("{{VANILLA_ITEMS}}", summary.VanillaItems.ToString("N0"))
                .Replace("{{WORKSHOP_ITEMS}}", summary.WorkshopItems.ToString("N0"))
                .Replace("{{WORKSHOP_MODS}}", summary.DistinctWorkshopMods.ToString("N0"))
                .Replace("{{ITEMS_JSON}}", dataJson.ToString())
                .Replace("{{MODS_JSON}}", modsJson.ToString());

            File.WriteAllText(path, html, new UTF8Encoding(false));
        }

        private static string EscapeCsv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "\"\"";
            // Spreadsheet apps run cells starting with these characters as formulas.
            if ("=+-@\t\r".IndexOf(value[0]) >= 0) value = "'" + value;
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
    }

    internal static class JsonHelper
    {
        public static string Quote(string? value)
        {
            if (value == null) return "\"\"";
            var sb = new StringBuilder(value.Length + 4);
            sb.Append('"');
            foreach (char c in value)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    // The output is inlined into a <script> block and a token template, so mod-supplied
                    // text must never be able to close the tag or form a {{PLACEHOLDER}}.
                    case '<': sb.Append("\\u003c"); break;
                    case '>': sb.Append("\\u003e"); break;
                    case '&': sb.Append("\\u0026"); break;
                    case '{': sb.Append("\\u007b"); break;
                    case '\u2028': sb.Append("\\u2028"); break;
                    case '\u2029': sb.Append("\\u2029"); break;
                    default:
                        if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }
    }
}
