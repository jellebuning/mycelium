using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.Restart.Jobs;

namespace Mycelium.Worker.Modules.Restart;

public static class DependencyInjection
{
    /// <summary>Registers the restart job. Register a platform implementation as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddRestartModule(this IServiceCollection services)
    {
        services.AddSingleton<IJob, RestartJob>();
        return services;
    }
}
