using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;
using Mycelium.Worker.Modules.Disks.Collectors;
using Mycelium.Worker.Modules.Disks.Linux.Reading;

namespace Mycelium.Worker.Modules.Disks.Linux;

public static class DependencyInjection
{
    public static IServiceCollection AddLinuxDisk(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, DiskCollector>();
        services.AddSingleton<IDiskReader, LinuxDiskReader>();
        return services;
    }
}
