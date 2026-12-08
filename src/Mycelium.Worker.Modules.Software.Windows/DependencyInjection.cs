using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Software.Abstractions.Reading;
using Mycelium.Worker.Modules.Software.Collectors;
using Mycelium.Worker.Modules.Software.Windows.Reading;

namespace Mycelium.Worker.Modules.Software.Windows;

public static class DependencyInjection
{
    public static IServiceCollection AddWindowsSoftware(this IServiceCollection services)
    {
        services.AddSoftwareApi();
        services.AddSingleton<IWorkerModule, SoftwareCollector>();
        services.AddSingleton<ISoftwareReader, WindowsSoftwareReader>();
        return services;
    }
}
