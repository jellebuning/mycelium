using System.Security.Claims;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices;

public sealed class GetAllDevicesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/devices", HandleAsync)
            .WithName("GetAllDevices")
            .WithTags("Devices")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync(ClaimsPrincipal user, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllDevicesQuery(user.GetId()), cancellationToken);
        return result.ToHttpResult();
    }
}
