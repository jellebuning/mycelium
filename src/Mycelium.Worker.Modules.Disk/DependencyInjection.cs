using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disk.Collectors;

namespace Mycelium.Worker.Modules.Disk;

public static class DependencyInjection
{
    /// <summary>Registers the disk collector. Register a platform reader as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddDiskModule(this IServiceCollection services)
    {
        services.AddSingleton<ICollector, DiskCollector>();
        return services;
    }
}
