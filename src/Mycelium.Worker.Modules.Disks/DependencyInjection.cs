using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.Disks.Api;

namespace Mycelium.Worker.Modules.Disks;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddDisksApi()
        {
            services.AddHttpClient<IDisksApi, DisksApi>();
            return services;
        }
    }
}
