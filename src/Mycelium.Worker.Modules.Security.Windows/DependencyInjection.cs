using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Security.Abstractions.Reading;
using Mycelium.Worker.Modules.Security.Abstractions.Scanning;
using Mycelium.Worker.Modules.Security.Collectors;
using Mycelium.Worker.Modules.Security.Jobs;
using Mycelium.Worker.Modules.Security.Windows.Reading;
using Mycelium.Worker.Modules.Security.Windows.Scanning;

namespace Mycelium.Worker.Modules.Security.Windows;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWindowsSecurity()
        {
            services.AddSecurityApi();
            services.AddSingleton<IWorkerModule, SecurityInfoCollector>();
            services.AddSingleton<IFirewallSettingsReader, FirewallSettingsReader>();
            services.AddSingleton<ISecurityInfoReader, WindowsSecurityInfoReader>();
            services.AddSingleton<IWorkerModule, SecurityScanJob>();
            services.AddSingleton<ISecurityScanner, WinDefenderScanner>();
            return services;
        }
    }
}
