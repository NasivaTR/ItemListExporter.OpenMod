using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using ItemListExporter.OpenMod.Models;
using ItemListExporter.OpenMod.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenMod.API.Plugins;
using OpenMod.Unturned.Plugins;
using SDG.Unturned;

[assembly: PluginMetadata("ItemListExporter.OpenMod", DisplayName = "ItemListExporter", Author = "Nasiva", Description = "Exports all loaded Vanilla and Steam Workshop items to TXT, CSV, Workshop list, and HTML.")]

namespace ItemListExporter.OpenMod
{
    public class ItemListExporterPlugin : OpenModUnturnedPlugin
    {
        private readonly IConfiguration m_Configuration;
        private readonly ILogger<ItemListExporterPlugin> m_Logger;
        private volatile bool _exportInProgress;
        private volatile bool _startupExportTriggered;

        public ItemListExporterPlugin(
            IConfiguration configuration,
            ILogger<ItemListExporterPlugin> logger,
            IServiceProvider serviceProvider) : base(serviceProvider)
        {
            m_Configuration = configuration;
            m_Logger = logger;
        }

        public bool IsExportRunning => _exportInProgress;

        protected override UniTask OnLoadAsync()
        {
            ExporterOptions options = ReadOptions();
            if (!options.SilentMode)
            {
                m_Logger.LogInformation("ItemListExporter.OpenMod loaded.");
            }

            if (Level.isLoaded && options.ExportOnStartup)
            {
                _startupExportTriggered = true;
                _ = RunExportInBackgroundAsync(sendWebhook: true, allowAutoUnload: true);
            }

            return UniTask.CompletedTask;
        }

        protected override UniTask OnUnloadAsync()
        {
            ExporterOptions options = ReadOptions();
            if (!options.SilentMode)
            {
                m_Logger.LogInformation("ItemListExporter.OpenMod unloaded.");
            }

            return UniTask.CompletedTask;
        }

        public void TriggerStartupExportIfNeeded()
        {
            if (_startupExportTriggered)
            {
                return;
            }

            ExporterOptions options = ReadOptions();
            if (!options.ExportOnStartup)
            {
                return;
            }

            _startupExportTriggered = true;
            _ = RunExportInBackgroundAsync(sendWebhook: true, allowAutoUnload: true);
        }

        public async Task<ItemExportSummary?> ExportAsync(bool sendWebhook, bool allowAutoUnload)
        {
            if (_exportInProgress)
            {
                return null;
            }

            _exportInProgress = true;
            ExporterOptions options = ReadOptions();
            string exportDirectory = Path.Combine(WorkingDirectory, "Exports");

            try
            {
                await UniTask.SwitchToMainThread();
                ItemExportSnapshot snapshot = ItemCollector.CaptureSnapshot();

                await UniTask.SwitchToThreadPool();
                List<ItemExportRecord> items = ItemCollector.BuildSortedAndSummarize(snapshot, options, out ItemExportSummary summary);
                ExportWriter.WriteAll(items, summary, options, exportDirectory);

                if (sendWebhook && options.EnableWebhook)
                {
                    await WebhookSender.SendAsync(summary, options, m_Logger).ConfigureAwait(false);
                }

                if (!options.SilentMode)
                {
                    m_Logger.LogInformation(
                        "Exported {Total} items ({Vanilla} vanilla, {Workshop} workshop, {Mods} mods).",
                        summary.TotalItems, summary.VanillaItems, summary.WorkshopItems, summary.DistinctWorkshopMods);
                }

                if (allowAutoUnload && options.AutoUnloadAfterExport && IsComponentAlive)
                {
                    await UniTask.SwitchToMainThread();
                    await UnloadAsync();
                }

                return summary;
            }
            catch (Exception ex)
            {
                if (!options.SilentMode)
                {
                    m_Logger.LogError(ex, "Item export failed.");
                }
                throw;
            }
            finally
            {
                _exportInProgress = false;
            }
        }

        private async UniTaskVoid RunExportInBackgroundAsync(bool sendWebhook, bool allowAutoUnload)
        {
            try
            {
                await ExportAsync(sendWebhook, allowAutoUnload);
            }
            catch
            {
                // Logged inside ExportAsync when SilentMode is false
            }
        }

        private ExporterOptions ReadOptions()
        {
            return new ExporterOptions
            {
                SilentMode = m_Configuration.GetValue("silentMode", true),
                ExportOnStartup = m_Configuration.GetValue("exportOnStartup", true),
                AutoUnloadAfterExport = m_Configuration.GetValue("autoUnloadAfterExport", true),
                ExportTxt = m_Configuration.GetValue("exportTxt", true),
                ExportCsv = m_Configuration.GetValue("exportCsv", true),
                ExportHtml = m_Configuration.GetValue("exportHtml", true),
                ExportWorkshopList = m_Configuration.GetValue("exportWorkshopList", true),
                SortBy = m_Configuration.GetValue<string>("sortBy") ?? "Id",
                EnableWebhook = m_Configuration.GetValue("enableWebhook", false),
                WebhookUrl = m_Configuration.GetValue<string>("webhookUrl") ?? string.Empty
            };
        }
    }
}
