using Microsoft.Extensions.DependencyInjection;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Features.Jobs.Sweeping;

namespace Mycelium.Api.Features.Jobs;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddJobsFeature()
        {
            services.AddScoped<JobDefinitionResolver>();
            services.AddScoped<InterruptedRunSweep>();
            return services;
        }
    }
}
