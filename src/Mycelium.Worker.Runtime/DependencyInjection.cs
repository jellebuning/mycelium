using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Runtime.Processes;
using Mycelium.Worker.Runtime.Scheduling;

namespace Mycelium.Worker.Runtime;

public static class DependencyInjection
{
    public static IServiceCollection AddWorkerRuntime(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IProcessRunner, ProcessRunner>();
        services.AddSingleton<WorkerScheduler>();
        services.AddSingleton<ICommandDispatcher>(sp => sp.GetRequiredService<WorkerScheduler>());
        services.AddHostedService(sp => sp.GetRequiredService<WorkerScheduler>());
        return services;
    }
}
