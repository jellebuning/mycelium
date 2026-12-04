using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.v1.ReportTimeSyncResult;

public sealed class ReportTimeSyncResultEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/devices/{id}/time-sync/result", HandleAsync)
            .WithName("ReportTimeSyncResult")
            .WithTags("Jobs")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromBody] JobRunReportDto<TimeSyncResultDto> body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReportTimeSyncResultCommand(id, body), cancellationToken);
        return result.ToHttpResult();
    }
}
