using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disks.Abstractions.Cleaning;
using Mycelium.Worker.Modules.Disks.Abstractions.FileSystem;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;
using Mycelium.Worker.Modules.Disks.Collectors;
using Mycelium.Worker.Modules.Disks.Jobs;
using Mycelium.Worker.Modules.Disks.Linux.Cleaning;
using Mycelium.Worker.Modules.Disks.Linux.Reading;

namespace Mycelium.Worker.Modules.Disks.Linux;

public static class DependencyInjection
{
    /// <summary>Needs an <c>IProcessRunner</c> registered by the host.</summary>
    public static IServiceCollection AddLinuxDisks(this IServiceCollection services)
    {
        services.AddDisksApi();
        services.AddSingleton<IWorkerModule, DiskCollector>();
        services.AddSingleton<IDiskReader, LinuxDiskReader>();
        services.AddSingleton<IWorkerModule, DiskCleanupJob>();
        services.TryAddSingleton<IFileSystem, PhysicalFileSystem>();
        services.AddSingleton<IDiskCleaner, LinuxDiskCleaner>();
        return services;
    }
}
