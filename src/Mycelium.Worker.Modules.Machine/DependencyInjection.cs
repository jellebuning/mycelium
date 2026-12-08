using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Machine.Api;

namespace Mycelium.Worker.Modules.Machine;

public static class DependencyInjection
{
    public static IServiceCollection AddMachineApi(this IServiceCollection services)
    {
        services.AddHttpClient<IMachineApi, MachineApi>();
        return services;
    }
}
