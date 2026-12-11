using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mycelium.Worker.Abstractions.Commands;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Runtime.Api;
using Mycelium.Worker.Runtime.Execution;
using Mycelium.Worker.Runtime.Processes;
using Mycelium.Worker.Runtime.Scheduling;

namespace Mycelium.Worker.Runtime;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWorkerRuntime()
        {
            services.TryAddSingleton<IProcessRunner, ProcessRunner>();
            services.AddHttpClient<IJobDefinitionsApi, JobDefinitionsApi>();
            services.AddHttpClient<IJobRunsApi, JobRunsApi>();
            services.AddHttpClient<IModuleStatusApi, ModuleStatusApi>();
            services.AddSingleton<ModuleRunner>();
            services.AddSingleton<ICommandDispatcher, CommandDispatcher>();
            services.AddHostedService<WorkerScheduler>();
            return services;
        }
    }
}
