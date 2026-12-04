using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;
using Mycelium.Worker.Modules.Machine.Jobs;
using Mycelium.Worker.Modules.Machine.Linux.Restarting;

namespace Mycelium.Worker.Modules.Machine.Linux;

public static class DependencyInjection
{
    public static IServiceCollection AddLinuxMachine(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, RestartJob>();
        services.AddSingleton<IDeviceRestarter, LinuxDeviceRestarter>();
        return services;
    }
}
