using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Jobs.v1.ClaimJobRun;

public sealed class ClaimJobRunEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/devices/{id}/jobs/{key}/runs/{runId}/claim", HandleAsync)
            .WithName("ClaimJobRun")
            .WithTags("Jobs")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromRoute] string key, [FromRoute] int runId, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ClaimJobRunCommand(id, key, runId), cancellationToken);
        return result.ToHttpResult();
    }
}
