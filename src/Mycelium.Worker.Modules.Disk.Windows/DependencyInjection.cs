using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Disks.Abstractions.Reading;
using Mycelium.Worker.Modules.Disks.Collectors;
using Mycelium.Worker.Modules.Disks.Windows.Reading;

namespace Mycelium.Worker.Modules.Disks.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsDisk(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, DiskCollector>();
        services.AddSingleton<IDiskReader, WindowsDiskReader>();
        return services;
    }
}
