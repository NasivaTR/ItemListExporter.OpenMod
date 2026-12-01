using System;
using System.Collections.Generic;

namespace ItemListExporter.OpenMod.Models
{
    public sealed class ExporterOptions
    {
        public bool SilentMode { get; set; } = true;
        public bool ExportOnStartup { get; set; } = true;
        public bool AutoUnloadAfterExport { get; set; } = true;
        public bool ExportTxt { get; set; } = true;
        public bool ExportCsv { get; set; } = true;
        public bool ExportHtml { get; set; } = true;
        public bool ExportWorkshopList { get; set; } = true;
        public string SortBy { get; set; } = "Id";
        public bool EnableWebhook { get; set; }
        public string WebhookUrl { get; set; } = string.Empty;
    }

    public sealed class ItemExportRecord
    {
        public ushort Id { get; set; }
        public string Guid { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Rarity { get; set; } = string.Empty;
        public string Slot { get; set; } = string.Empty;
        public byte SizeX { get; set; }
        public byte SizeY { get; set; }
        public int MaxAmount { get; set; }
        public byte CountMin { get; set; }
        public byte CountMax { get; set; }
        public byte QualityMin { get; set; }
        public byte QualityMax { get; set; }
        public string Useable { get; set; } = string.Empty;
        public bool CanEquip { get; set; }
        public bool CanUseUnderwater { get; set; }
        public bool IsPro { get; set; }
        public float MoveSpeed { get; set; }
        public bool IsWorkshop { get; set; }
        public ulong WorkshopFileId { get; set; }
        public string OriginName { get; set; } = "Vanilla";
    }

    public sealed class WorkshopModSummary
    {
        public ulong WorkshopFileId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }

    public sealed class ItemExportSnapshot
    {
        public string ServerName { get; set; } = string.Empty;
        public string MapName { get; set; } = string.Empty;
        public DateTime CapturedAtUtc { get; set; }
        public List<ItemExportRecord> RawItems { get; set; } = new List<ItemExportRecord>();
    }

    public sealed class ItemExportSummary
    {
        public string ServerName { get; set; } = string.Empty;
        public string MapName { get; set; } = string.Empty;
        public DateTime ExportedAtUtc { get; set; }
        public int TotalItems { get; set; }
        public int VanillaItems { get; set; }
        public int WorkshopItems { get; set; }
        public int DistinctWorkshopMods { get; set; }
        public List<WorkshopModSummary> WorkshopMods { get; set; } = new List<WorkshopModSummary>();
        public string? TxtPath { get; set; }
        public string? CsvPath { get; set; }
        public string? HtmlPath { get; set; }
        public string? WorkshopListPath { get; set; }
    }
}
