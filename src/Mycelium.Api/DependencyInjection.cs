using Mycelium.Api.Background;
using Mycelium.Api.Endpoints.Pipelines;

namespace Mycelium.Api;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddMediatorHandlers()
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

        public IServiceCollection AddBackgroundServices()
        {
            services.AddHostedService<InterruptedRunSweepService>();
            return services;
        }
    }
}
