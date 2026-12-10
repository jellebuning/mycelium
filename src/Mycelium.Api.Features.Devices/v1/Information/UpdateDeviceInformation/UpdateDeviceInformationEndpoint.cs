using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Information;

namespace Mycelium.Api.Features.Devices.v1.Information.UpdateDeviceInformation;

public sealed class UpdateDeviceInformationEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/devices/{id}", HandleAsync)
            .WithName("UpdateDeviceInformation")
            .WithTags("Devices")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromBody] InformationDto body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateDeviceInformationCommand(id, body), cancellationToken);
        return result.ToHttpResult();
    }
}
