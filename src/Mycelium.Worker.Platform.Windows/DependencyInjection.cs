using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mycelium.Worker.Abstractions.Windows;
using Mycelium.Worker.Platform.Windows.Registry;
using Mycelium.Worker.Platform.Windows.Wmi;

namespace Mycelium.Worker.Platform.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsPlatform(this IServiceCollection services)
    {
        services.TryAddSingleton<IWmiQueryService, WmiQueryService>();
        services.TryAddSingleton<IRegistryService, RegistryService>();
        return services;
    }
}
