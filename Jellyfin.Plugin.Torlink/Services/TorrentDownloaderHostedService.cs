using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Jellyfin.Plugin.TorrentDownloader.Services
{
    public sealed class TorrentDownloaderServiceRegistrator : MediaBrowser.Controller.Plugins.IPluginServiceRegistrator
    {
        public void RegisterServices(IServiceCollection services, MediaBrowser.Controller.IServerApplicationHost applicationHost)
        {
            services.AddSingleton<ITorrentEngine, TorrentEngine>();
            services.AddSingleton<IDownloadManager, DownloadManager>();
            services.AddSingleton<IStorageManager, StorageManager>();
            services.AddTransient<IImportOrchestrator, ImportOrchestrator>();
            services.AddHostedService<TorrentDownloaderHostedService>();
        }
    }

    internal sealed class TorrentDownloaderHostedService : IHostedService
    {
        private readonly IServiceProvider _services;

        public TorrentDownloaderHostedService(IServiceProvider services) => _services = services;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            var plugin = TorrentDownloaderPlugin.Instance
                ?? throw new InvalidOperationException("Torrent Downloader plugin was not loaded");
            return plugin.InitializeServicesAsync(_services);
        }

        public Task StopAsync(CancellationToken cancellationToken)
            => TorrentDownloaderPlugin.Instance?.ShutdownServicesAsync() ?? Task.CompletedTask;
    }
}
