using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Jobs.v1.ClearJobOverride;

public sealed class ClearJobOverrideEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/devices/{id}/jobs/{key}/override", HandleAsync)
            .WithName("ClearJobOverride")
            .WithTags("Jobs")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromRoute] string key, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ClearJobOverrideCommand(id, key), cancellationToken);
        return result.ToHttpResult();
    }
}
