using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Abstractions.Modules;
using Mycelium.Worker.Modules.Access.Abstractions.Access;
using Mycelium.Worker.Modules.Access.AnyDesk.Services;
using Mycelium.Worker.Modules.Access.Jobs;

namespace Mycelium.Worker.Modules.Access.AnyDesk;

public static class DependencyInjection
{
    public static IServiceCollection AddAnyDeskRemoteAccess(this IServiceCollection services)
    {
        services.AddSingleton<IWorkerModule, RemoteAccessJob>();
        services.AddSingleton<IServiceControllerWrapper>(new ServiceControllerWrapper("AnyDesk Service"));
        services.AddSingleton<IRemoteAccessService, AnyDeskService>();
        return services;
    }
}
