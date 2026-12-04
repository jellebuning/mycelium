using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.DiskCleanup.Abstractions.FileSystem;
using Mycelium.Worker.Modules.DiskCleanup.Jobs;

namespace Mycelium.Worker.Modules.DiskCleanup;

public static class DependencyInjection
{
    /// <summary>Registers the disk cleanup job. Register a platform cleaner as well, otherwise the job is reported as unsupported.</summary>
    public static IServiceCollection AddDiskCleanupModule(this IServiceCollection services)
    {
        services.TryAddSingleton<IFileSystem, PhysicalFileSystem>();
        services.AddSingleton<IJob, DiskCleanupJob>();
        return services;
    }
}
