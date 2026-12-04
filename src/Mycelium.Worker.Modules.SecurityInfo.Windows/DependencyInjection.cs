using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.SecurityInfo.Abstractions.Reading;
using Mycelium.Worker.Modules.SecurityInfo.Windows.Reading;

namespace Mycelium.Worker.Modules.SecurityInfo.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsSecurityInfoReader(this IServiceCollection services)
    {
        services.AddSingleton<IFirewallSettingsReader, FirewallSettingsReader>();
        services.AddSingleton<ISecurityInfoReader, WindowsSecurityInfoReader>();
        return services;
    }
}
