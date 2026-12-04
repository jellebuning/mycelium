using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.TimeSync.Jobs;

namespace Mycelium.Worker.Modules.TimeSync;

public static class DependencyInjection
{
    /// <summary>Registers the time-sync job. Register a platform implementation as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddTimeSyncModule(this IServiceCollection services)
    {
        services.AddSingleton<IJob, TimeSyncJob>();
        return services;
    }
}
