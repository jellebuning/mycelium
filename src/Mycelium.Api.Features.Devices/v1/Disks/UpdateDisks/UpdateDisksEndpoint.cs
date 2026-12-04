using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Disks;

namespace Mycelium.Api.Features.Devices.v1.Disks.UpdateDisks;

public sealed class UpdateDisksEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/devices/{id}/disks", HandleAsync)
            .WithName("UpdateDisks")
            .WithTags("Devices")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromBody] List<DiskDto> body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateDisksCommand(id, body), cancellationToken);
        return result.ToHttpResult();
    }
}
