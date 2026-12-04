using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Security;

namespace Mycelium.Api.Features.Devices.v1.Security.UpdateSecurityInformation;

public sealed class UpdateSecurityInformationEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/devices/{id}/security", HandleAsync)
            .WithName("UpdateSecurityInformation")
            .WithTags("Devices")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromBody] SecurityDto body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateSecurityInformationCommand(id, body), cancellationToken);
        return result.ToHttpResult();
    }
}
