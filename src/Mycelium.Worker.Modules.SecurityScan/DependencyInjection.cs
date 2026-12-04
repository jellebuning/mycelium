using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.SecurityScan.Jobs;

namespace Mycelium.Worker.Modules.SecurityScan;

public static class DependencyInjection
{
    /// <summary>Registers the security-scan job. Register a platform implementation as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddSecurityScanModule(this IServiceCollection services)
    {
        services.AddSingleton<IJob, SecurityScanJob>();
        return services;
    }
}
