using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;
using Mycelium.Worker.Modules.Disks.Abstractions.FileSystem;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;
using Mycelium.Worker.Modules.Disks.Collectors;
using Mycelium.Worker.Modules.Disks.Jobs;
using Mycelium.Worker.Modules.Disks.Windows.Cleaning;
using Mycelium.Worker.Modules.Disks.Windows.Reading;

namespace Mycelium.Worker.Modules.Disks.Windows;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWindowsDisks()
        {
            services.AddDisksApi();
            services.AddSingleton<IWorkerModule, DiskCollector>();
            services.AddSingleton<IDiskReader, WindowsDiskReader>();
            services.AddSingleton<IWorkerModule, DiskCleanupJob>();
            services.TryAddSingleton<IFileSystem, PhysicalFileSystem>();
            services.AddSingleton<IDiskCleaner>(provider => new WindowsDiskCleaner(
                provider.GetRequiredService<IFileSystem>(),
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) ?? string.Empty,
                provider.GetRequiredService<TimeProvider>()));
            return services;
        }
    }
}
