using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Security.Api;

namespace Mycelium.Worker.Modules.Security;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddSecurityApi()
        {
            services.AddHttpClient<ISecurityApi, SecurityApi>();
            return services;
        }
    }
}
