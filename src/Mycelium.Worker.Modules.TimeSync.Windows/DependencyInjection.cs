using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.TimeSync.Abstractions.Synchronizing;
using Mycelium.Worker.Modules.TimeSync.Windows.Synchronizing;

namespace Mycelium.Worker.Modules.TimeSync.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsTimeSynchronizer(this IServiceCollection services)
    {
        services.AddSingleton<ITimeSynchronizer, WindowsTimeSynchronizer>();
        return services;
    }
}
