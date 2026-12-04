using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.SecurityInfo.Collectors;

namespace Mycelium.Worker.Modules.SecurityInfo;

public static class DependencyInjection
{
    /// <summary>Registers the security-info collector. Register a platform reader as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddSecurityInfoModule(this IServiceCollection services)
    {
        services.AddSingleton<ICollector, SecurityInfoCollector>();
        return services;
    }
}
