using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;
using Mycelium.Worker.Modules.Machine.Jobs;
using Mycelium.Worker.Modules.Machine.Windows.Restarting;

namespace Mycelium.Worker.Modules.Machine.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsRestart(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, RestartJob>();
        services.AddSingleton<IDeviceRestarter, WindowsDeviceRestarter>();
        return services;
    }
}
