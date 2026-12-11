using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.v1.ReportJobFailure;

public sealed class ReportJobFailureEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/devices/{id}/jobs/{key}/failure", HandleAsync)
            .WithName("ReportJobFailure")
            .WithTags("Jobs")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromRoute] string key, [FromBody] JobRunEnvelopeDto body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReportJobFailureCommand(id, key, body), cancellationToken);
        return result.ToHttpResult();
    }
}
