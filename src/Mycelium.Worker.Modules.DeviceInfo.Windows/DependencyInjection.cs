using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.DeviceInfo.Abstractions.Reading;
using Mycelium.Worker.Modules.DeviceInfo.Windows.Hardware;
using Mycelium.Worker.Modules.DeviceInfo.Windows.Reading;

namespace Mycelium.Worker.Modules.DeviceInfo.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsDeviceInfoReader(this IServiceCollection services)
    {
        services.AddSingleton<IMemoryInfoProvider, MemoryInfoProvider>();
        services.AddSingleton<IDeviceInfoReader, WindowsDeviceInfoReader>();
        return services;
    }
}
