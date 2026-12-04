using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Software.Collectors;

namespace Mycelium.Worker.Modules.Software;

public static class DependencyInjection
{
    /// <summary>Registers the software collector. Register a platform reader as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddSoftwareModule(this IServiceCollection services)
    {
        services.AddSingleton<ICollector, SoftwareCollector>();
        return services;
    }
}
