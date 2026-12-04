using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Restart.Abstractions.Restarting;
using Mycelium.Worker.Modules.Restart.Windows.Restarting;

namespace Mycelium.Worker.Modules.Restart.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsDeviceRestarter(this IServiceCollection services)
    {
        services.AddSingleton<IDeviceRestarter, WindowsDeviceRestarter>();
        return services;
    }
}
