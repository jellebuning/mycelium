using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Restart.Abstractions.Restarting;
using Mycelium.Worker.Modules.Restart.Linux.Restarting;

namespace Mycelium.Worker.Modules.Restart.Linux;

public static class DependencyInjection
{
    public static IServiceCollection AddLinuxDeviceRestarter(this IServiceCollection services)
    {
        services.AddSingleton<IDeviceRestarter, LinuxDeviceRestarter>();
        return services;
    }
}
