using Microsoft.Extensions.DependencyInjection;
using Mycelium.Worker.Modules.RemoteAccess.AnyDesk.Services;
using Mycelium.Worker.Modules.RemoteAccess.Abstractions.Access;

namespace Mycelium.Worker.Modules.RemoteAccess.AnyDesk;

public static class DependencyInjection
{
    public static IServiceCollection AddAnyDeskRemoteAccess(this IServiceCollection services)
    {
        services.AddSingleton<IServiceControllerWrapper>(new ServiceControllerWrapper("AnyDesk Service"));
        services.AddSingleton<IRemoteAccessService, AnyDeskService>();
        return services;
    }
}
