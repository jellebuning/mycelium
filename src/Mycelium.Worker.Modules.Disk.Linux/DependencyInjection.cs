using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Disk.Abstractions.Reading;
using Mycelium.Worker.Modules.Disk.Linux.Reading;

namespace Mycelium.Worker.Modules.Disk.Linux;

public static class DependencyInjection
{
    public static IServiceCollection AddLinuxDiskReader(this IServiceCollection services)
    {
        services.AddSingleton<IDiskReader, LinuxDiskReader>();
        return services;
    }
}
