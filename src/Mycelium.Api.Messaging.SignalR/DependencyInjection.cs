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
    extension(IServiceCollection services)
    {
        public IServiceCollection AddSignalRMessaging()
        {
            services.AddSignalR();
            services.AddSingleton<IDeviceConnectionTracker, DeviceConnectionTracker>();
            services.AddScoped<IDeviceMessenger, SignalRDeviceMessenger>();

            return services;
        }
    }

    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointRouteBuilder MapDeviceMessageHub()
        {
            endpoints.MapHub<DeviceMessageHub>(nameof(DeviceMessageHub));
            return endpoints;
        }
    }
}
