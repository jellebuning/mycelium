using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.DeviceInfo.Collectors;

namespace Mycelium.Worker.Modules.DeviceInfo;

public static class DependencyInjection
{
    /// <summary>Registers the device-info collector. Register a platform reader as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddDeviceInfoModule(this IServiceCollection services)
    {
        services.AddSingleton<ICollector, DeviceInfoCollector>();
        return services;
    }
}
