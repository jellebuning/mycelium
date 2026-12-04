using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Machine.Abstractions.Reading;
using Mycelium.Worker.Modules.Machine.Collectors;
using Mycelium.Worker.Modules.Machine.Windows.Hardware;
using Mycelium.Worker.Modules.Machine.Windows.Reading;

namespace Mycelium.Worker.Modules.Machine.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsDeviceInfo(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, DeviceInfoCollector>();
        services.AddSingleton<IMemoryInfoProvider, MemoryInfoProvider>();
        services.AddSingleton<IDeviceInfoReader, WindowsDeviceInfoReader>();
        return services;
    }
}
