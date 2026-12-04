using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;
using Mycelium.Worker.Modules.Disks.Abstractions.FileSystem;
using Mycelium.Worker.Modules.Disks.Jobs;
using Mycelium.Worker.Modules.Disks.Windows.Cleaning;

namespace Mycelium.Worker.Modules.Disks.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsDiskCleanup(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, DiskCleanupJob>();
        services.TryAddSingleton<IFileSystem, PhysicalFileSystem>();
        services.AddSingleton<IDiskCleaner>(provider => new WindowsDiskCleaner(
            provider.GetRequiredService<IFileSystem>(),
            Environment.GetFolderPath(Environment.SpecialFolder.Windows),
            Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)) ?? string.Empty));
        return services;
    }
}
