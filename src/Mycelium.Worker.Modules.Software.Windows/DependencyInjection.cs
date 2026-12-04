using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;
using Mycelium.Worker.Modules.Software.Windows.Reading;

namespace Mycelium.Worker.Modules.Software.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsSoftwareReader(this IServiceCollection services)
    {
        services.AddSingleton<ISoftwareReader, WindowsSoftwareReader>();
        return services;
    }
}
