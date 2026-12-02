using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Mycelium.Api.Messaging.SignalR.Hubs;

public static class DeviceHubMappingExtensions
{
    public static IEndpointRouteBuilder MapDeviceMessageHub(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHub<DeviceMessageHub>(nameof(DeviceMessageHub));
        return endpoints;
    }
}
