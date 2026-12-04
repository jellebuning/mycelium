using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Devices.v1.Security.GetSecurityInformation;

public sealed class GetSecurityInformationEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/devices/{id}/security", HandleAsync)
            .WithName("GetSecurityInformation")
            .WithTags("Devices")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSecurityInformationQuery(id), cancellationToken);
        return result.ToHttpResult();
    }
}
