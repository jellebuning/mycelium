using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Jobs.v1.GetDeviceJobs;

public sealed class GetDeviceJobsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/devices/{id}/jobs", HandleAsync)
            .WithName("GetDeviceJobs")
            .WithTags("Jobs")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDeviceJobsQuery(id), cancellationToken);
        return result.ToHttpResult();
    }
}
