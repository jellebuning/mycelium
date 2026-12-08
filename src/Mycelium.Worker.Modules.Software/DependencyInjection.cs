using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Software.Api;

namespace Mycelium.Worker.Modules.Software;

public static class DependencyInjection
{
    public static IServiceCollection AddSoftwareApi(this IServiceCollection services)
    {
        services.AddHttpClient<ISoftwareApi, SoftwareApi>();
        return services;
    }
}
