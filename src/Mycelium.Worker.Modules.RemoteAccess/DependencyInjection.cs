using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Jobs;
using Mycelium.Worker.Modules.RemoteAccess.Jobs;

namespace Mycelium.Worker.Modules.RemoteAccess;

public static class DependencyInjection
{
    /// <summary>Registers the remote-access job. Register a platform implementation as well, otherwise the module is reported as unsupported.</summary>
    public static IServiceCollection AddRemoteAccessModule(this IServiceCollection services)
    {
        services.AddSingleton<IJob, RemoteAccessJob>();
        return services;
    }
}
