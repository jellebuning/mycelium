using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Software;

namespace Mycelium.Api.Features.Devices.v1.Software.UpdateSoftwareInformation;

public sealed class UpdateSoftwareInformationEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/devices/{id}/software", HandleAsync)
            .WithName("UpdateSoftwareInformation")
            .WithTags("Devices")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromBody] List<SoftwareDto> body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateSoftwareInformationCommand(id, body), cancellationToken);
        return result.ToHttpResult();
    }
}
