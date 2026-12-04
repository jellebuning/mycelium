using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.v1.SetJobOverride;

public sealed class SetJobOverrideEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/devices/{id}/jobs/{key}/override", HandleAsync)
            .WithName("SetJobOverride")
            .WithTags("Jobs")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromRoute] string key, [FromBody] SetJobOverrideRequest body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SetJobOverrideCommand(id, key, body), cancellationToken);
        return result.ToHttpResult();
    }
}
