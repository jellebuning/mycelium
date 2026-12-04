using Mycelium.Api.Background;
using Mycelium.Api.Endpoints.Pipelines;

namespace Mycelium.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddMediatorHandlers(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.PipelineBehaviors =
            [
                typeof(UnhandledExceptionBehavior<,>),
                typeof(LoggingBehavior<,>),
                typeof(ValidationBehavior<,>)
            ];
        });

        return services;
    }

    public static IServiceCollection AddBackgroundServices(this IServiceCollection services)
    {
        services.AddHostedService<InterruptedRunSweepService>();
        return services;
    }
}
