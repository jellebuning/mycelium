using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Software.Api;

namespace Mycelium.Worker.Modules.Software;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddSoftwareApi()
        {
            services.AddHttpClient<ISoftwareApi, SoftwareApi>();
            return services;
        }
    }
}
