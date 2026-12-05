using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using ItemListExporter.OpenMod.Models;
using SDG.Provider;
using SDG.Unturned;
using Steamworks;

namespace ItemListExporter.OpenMod.Services
{
    public static class ItemCollector
    {
        private static readonly FieldInfo? AssetOriginField =
            typeof(Asset).GetField("origin", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        private static readonly Regex WorkshopPathRegex =
            new Regex(@"workshop[/\\]content[/\\](?:304930[/\\])?(\d{6,})", RegexOptions.IgnoreCase);

        private static readonly Regex TrailingIdRegex =
            new Regex(@"\s*[\(\[]?\b\d{6,}\b[\)\]]?\s*$");

        public static ItemExportSnapshot CaptureSnapshot()
        {
            var assets = new List<ItemAsset>();
            Assets.find(assets);

            var workshopNames = new Dictionary<ulong, string>();
            var rawItems = new List<ItemExportRecord>(assets.Count);

            foreach (ItemAsset asset in assets)
            {
                if (asset == null)
                {
                    continue;
                }

                AssetOrigin? origin = AssetOriginField?.GetValue(asset) as AssetOrigin;
                ulong workshopId = GetWorkshopFileId(asset, origin);
#pragma warning disable CS0618
                bool isWorkshop = asset.assetOrigin == EAssetOrigin.WORKSHOP || workshopId > 0;
#pragma warning restore CS0618

                string originName = ResolveCleanOriginName(asset, origin, isWorkshop, workshopId, workshopNames);

                rawItems.Add(new ItemExportRecord
                {
                    Id = asset.id,
                    Guid = asset.GUID.ToString("N"),
                    AssetName = asset.name ?? string.Empty,
                    Name = string.IsNullOrWhiteSpace(asset.itemName) ? (asset.name ?? string.Empty) : asset.itemName.Trim(),
                    Description = CleanSingleLine(asset.itemDescription),
                    Type = asset.type.ToString(),
                    Rarity = asset.rarity.ToString(),
                    Slot = asset.slot.ToString(),
                    SizeX = asset.size_x,
                    SizeY = asset.size_y,
                    MaxAmount = asset.MaxAmount,
                    CountMin = asset.countMin,
                    CountMax = asset.countMax,
                    QualityMin = asset.qualityMin,
                    QualityMax = asset.qualityMax,
                    Useable = asset.useable ?? string.Empty,
                    CanEquip = asset.canPlayerEquip,
                    CanUseUnderwater = asset.canUseUnderwater,
                    IsPro = asset.isPro,
                    MoveSpeed = asset.equipableMovementSpeedMultiplier,
                    IsWorkshop = isWorkshop,
                    WorkshopFileId = workshopId,
                    OriginName = originName
                });
            }

            return new ItemExportSnapshot
            {
                ServerName = string.IsNullOrWhiteSpace(Provider.serverName) ? "Unturned Server" : Provider.serverName,
                MapName = Level.info != null ? Level.info.name : "Unknown",
                CapturedAtUtc = DateTime.UtcNow,
                RawItems = rawItems
            };
        }

        public static List<ItemExportRecord> BuildSortedAndSummarize(
            ItemExportSnapshot snapshot,
            ExporterOptions options,
            out ItemExportSummary summary)
        {
            var modMap = new Dictionary<ulong, WorkshopModSummary>();
            int vanillaCount = 0;
            int workshopCount = 0;

            foreach (ItemExportRecord item in snapshot.RawItems)
            {
                if (item.IsWorkshop)
                {
                    workshopCount++;
                    if (item.WorkshopFileId > 0)
                    {
                        if (!modMap.TryGetValue(item.WorkshopFileId, out WorkshopModSummary? mod))
                        {
                            mod = new WorkshopModSummary
                            {
                                WorkshopFileId = item.WorkshopFileId,
                                Name = item.OriginName,
                                ItemCount = 0
                            };
                            modMap[item.WorkshopFileId] = mod;
                        }
                        mod.ItemCount++;
                    }
                }
                else
                {
                    vanillaCount++;
                }
            }

            bool sortByName = string.Equals(options.SortBy, "Name", StringComparison.OrdinalIgnoreCase);
            snapshot.RawItems.Sort((a, b) =>
            {
                if (sortByName)
                {
                    int nameCmp = StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
                    return nameCmp != 0 ? nameCmp : a.Id.CompareTo(b.Id);
                }

                int idCmp = a.Id.CompareTo(b.Id);
                return idCmp != 0 ? idCmp : StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
            });

            summary = new ItemExportSummary
            {
                ServerName = snapshot.ServerName,
                MapName = snapshot.MapName,
                ExportedAtUtc = snapshot.CapturedAtUtc,
                TotalItems = snapshot.RawItems.Count,
                VanillaItems = vanillaCount,
                WorkshopItems = workshopCount,
                DistinctWorkshopMods = modMap.Count,
                WorkshopMods = modMap.Values
                    .OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList()
            };

            return snapshot.RawItems;
        }

        private static ulong GetWorkshopFileId(Asset asset, AssetOrigin? origin)
        {
            if (origin != null && origin.workshopFileId > 0)
            {
                return origin.workshopFileId;
            }

            if (!string.IsNullOrWhiteSpace(asset.absoluteOriginFilePath))
            {
                Match match = WorkshopPathRegex.Match(asset.absoluteOriginFilePath);
                if (match.Success && ulong.TryParse(match.Groups[1].Value, out ulong parsedId))
                {
                    return parsedId;
                }
            }

            return 0;
        }

        private static string ResolveCleanOriginName(
            Asset asset,
            AssetOrigin? origin,
            bool isWorkshop,
            ulong workshopId,
            Dictionary<ulong, string> cache)
        {
            if (!isWorkshop)
            {
#pragma warning disable CS0618
                return asset.assetOrigin == EAssetOrigin.CURATED ? "Curated" : "Vanilla";
#pragma warning restore CS0618
            }

            if (workshopId > 0 && cache.TryGetValue(workshopId, out string? cached))
            {
                return cached;
            }

            string? title = null;

            if (workshopId > 0 && TempSteamworksWorkshop.getCachedDetails(new PublishedFileId_t(workshopId), out CachedUGCDetails details))
            {
                string ugcTitle = details.GetTitle();
                if (!string.IsNullOrWhiteSpace(ugcTitle))
                {
                    title = ugcTitle.Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                title = CleanWorkshopOriginString(origin?.name ?? asset.GetOriginName());
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                title = "Workshop Mod";
            }

            if (workshopId > 0)
            {
                cache[workshopId] = title;
            }

            return title;
        }

        private static string CleanWorkshopOriginString(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return string.Empty;
            }

            string s = raw.Trim();
            if (s.StartsWith("Workshop File", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring("Workshop File".Length).Trim();
            }

            return TrailingIdRegex.Replace(s, string.Empty).Trim().Trim('"', '\'', '-', ':').Trim();
        }

        private static string CleanSingleLine(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ').Trim();
        }
    }
}
