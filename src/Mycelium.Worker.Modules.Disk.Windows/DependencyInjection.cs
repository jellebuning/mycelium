using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Disk.Abstractions.Reading;
using Mycelium.Worker.Modules.Disk.Windows.Reading;

namespace Mycelium.Worker.Modules.Disk.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsDiskReader(this IServiceCollection services)
    {
        services.AddSingleton<IDiskReader, WindowsDiskReader>();
        return services;
    }
}
