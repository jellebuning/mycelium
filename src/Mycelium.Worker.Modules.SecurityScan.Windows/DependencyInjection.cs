using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.SecurityScan.Abstractions.Scanning;
using Mycelium.Worker.Modules.SecurityScan.Windows.Scanning;

namespace Mycelium.Worker.Modules.SecurityScan.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsSecurityScanner(this IServiceCollection services)
    {
        services.AddSingleton<ISecurityScanner, WinDefenderScanner>();
        return services;
    }
}
