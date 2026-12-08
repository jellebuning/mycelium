using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Security.Api;

namespace Mycelium.Worker.Modules.Security;

public static class DependencyInjection
{
    public static IServiceCollection AddSecurityApi(this IServiceCollection services)
    {
        services.AddHttpClient<ISecurityApi, SecurityApi>();
        return services;
    }
}
