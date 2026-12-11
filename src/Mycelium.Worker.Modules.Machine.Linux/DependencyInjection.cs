using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Abstractions.Processes;
using Mycelium.Worker.Modules.Machine.Abstractions.Restarting;
using Mycelium.Worker.Modules.Machine.Jobs;
using Mycelium.Worker.Modules.Machine.Restarting;

namespace Mycelium.Worker.Modules.Machine.Linux;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddLinuxMachine()
        {
            services.AddSingleton<IWorkerModule, RestartJob>();
            services.AddSingleton<IDeviceRestarter>(provider 
                => new ProcessDeviceRestarter(provider.GetRequiredService<IProcessRunner>(), "shutdown", "-r +1 \"Restart requested from Mycelium\""));
            return services;
        }
    }
}
