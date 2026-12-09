using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Machine.Api;

namespace Mycelium.Worker.Modules.Machine;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddMachineApi()
        {
            services.AddHttpClient<IMachineApi, MachineApi>();
            return services;
        }
    }
}
