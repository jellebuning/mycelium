using System.Security.Claims;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.DiskCleanup;

public sealed class DiskCleanupEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/devices/{id}/disk-cleanup", HandleAsync)
            .WithName("DiskCleanup")
            .WithTags("Devices")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, ClaimsPrincipal user, [FromBody] DiskCleanupRequest? body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DiskCleanupCommand(id, user.GetId(), body?.MinimumAgeHours, body?.JournalRetentionDays), cancellationToken);
        return result.ToHttpResult();
    }
}
