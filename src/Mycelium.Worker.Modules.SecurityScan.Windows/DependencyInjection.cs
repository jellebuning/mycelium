using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Security.Abstractions.Scanning;
using Mycelium.Worker.Modules.Security.Jobs;
using Mycelium.Worker.Modules.Security.Windows.Scanning;

namespace Mycelium.Worker.Modules.Security.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsSecurityScan(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, SecurityScanJob>();
        services.AddSingleton<ISecurityScanner, WinDefenderScanner>();
        return services;
    }
}
