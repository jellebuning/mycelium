using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Machine.Abstractions.Synchronizing;
using Mycelium.Worker.Modules.Machine.Jobs;
using Mycelium.Worker.Modules.Machine.Windows.Synchronizing;

namespace Mycelium.Worker.Modules.Machine.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsTimeSync(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, TimeSyncJob>();
        services.AddSingleton<ITimeSynchronizer, WindowsTimeSynchronizer>();
        return services;
    }
}
