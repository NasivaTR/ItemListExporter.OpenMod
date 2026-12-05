using System;
using System.Drawing;
using Cysharp.Threading.Tasks;
using ItemListExporter.OpenMod.Models;
using Microsoft.Extensions.Localization;
using OpenMod.API.Plugins;
using OpenMod.Core.Commands;
using OpenMod.Unturned.Commands;

namespace ItemListExporter.OpenMod.Commands
{
    [Command("exportitems")]
    [CommandAlias("exportitem")]
    [CommandAlias("dumpitems")]
    [CommandDescription("Exports all loaded vanilla and Steam Workshop items to TXT, CSV, and HTML.")]
    [CommandSyntax("[nowebhook]")]
    public class CommandExportItems : UnturnedCommand
    {
        private readonly IPluginAccessor<ItemListExporterPlugin> m_PluginAccessor;
        private readonly IStringLocalizer m_StringLocalizer;

        public CommandExportItems(
            IPluginAccessor<ItemListExporterPlugin> pluginAccessor,
            IStringLocalizer stringLocalizer,
            IServiceProvider serviceProvider) : base(serviceProvider)
        {
            m_PluginAccessor = pluginAccessor;
            m_StringLocalizer = stringLocalizer;
        }

        protected override async UniTask OnExecuteAsync()
        {
            ItemListExporterPlugin? plugin = m_PluginAccessor.Instance;
            if (plugin == null)
            {
                return;
            }

            if (plugin.IsExportRunning)
            {
                await PrintAsync(m_StringLocalizer["commands:exportitems:already_running"], Color.Yellow);
                return;
            }

            bool skipWebhook = Context.Parameters.TryGet(0, out string? arg)
                && string.Equals(arg, "nowebhook", StringComparison.OrdinalIgnoreCase);

            await PrintAsync(m_StringLocalizer["commands:exportitems:started"], Color.Cyan);

            try
            {
                ItemExportSummary? summary = await plugin.ExportAsync(sendWebhook: !skipWebhook, allowAutoUnload: false);
                if (summary != null)
                {
                    await PrintAsync(
                        m_StringLocalizer["commands:exportitems:success", new
                        {
                            Total = summary.TotalItems,
                            Vanilla = summary.VanillaItems,
                            Workshop = summary.WorkshopItems
                        }],
                        Color.LimeGreen);
                }
            }
            catch (Exception ex)
            {
                await PrintAsync(
                    m_StringLocalizer["commands:exportitems:failed", new { Error = ex.Message }],
                    Color.Red);
            }
        }
    }
}
