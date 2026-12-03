using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Mycelium.Api.Messaging.Abstractions;
using Mycelium.Api.Messaging.SignalR.Connections;
using Mycelium.Api.Messaging.SignalR.Hubs;
using Mycelium.Api.Messaging.SignalR.Messaging;

namespace Mycelium.Api.Messaging.SignalR;

public static class DependencyInjection
{
    public static IServiceCollection AddSignalRMessaging(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddSingleton<IDeviceConnectionTracker, DeviceConnectionTracker>();
        services.AddScoped<IDeviceMessenger, SignalRDeviceMessenger>();

        return services;
    }

    public static IEndpointRouteBuilder MapDeviceMessageHub(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHub<DeviceMessageHub>(nameof(DeviceMessageHub));
        return endpoints;
    }
}
