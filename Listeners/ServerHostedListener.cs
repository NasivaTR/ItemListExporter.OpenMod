using System.Threading.Tasks;
using OpenMod.API.Eventing;
using OpenMod.API.Plugins;
using OpenMod.Unturned.Server.Events;

namespace ItemListExporter.OpenMod.Listeners
{
    public class ServerHostedListener : IEventListener<UnturnedServerHostedEvent>
    {
        private readonly IPluginAccessor<ItemListExporterPlugin> m_PluginAccessor;

        public ServerHostedListener(IPluginAccessor<ItemListExporterPlugin> pluginAccessor)
        {
            m_PluginAccessor = pluginAccessor;
        }

        public Task HandleEventAsync(object? sender, UnturnedServerHostedEvent @event)
        {
            m_PluginAccessor.Instance?.TriggerStartupExportIfNeeded();
            return Task.CompletedTask;
        }
    }
}
