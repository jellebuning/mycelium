using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Disks.Api;

namespace Mycelium.Worker.Modules.Disks;

public static class DependencyInjection
{
    public static IServiceCollection AddDisksApi(this IServiceCollection services)
    {
        services.AddHttpClient<IDisksApi, DisksApi>();
        return services;
    }
}
