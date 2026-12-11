using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.v1.ReportRemoteAccessResult;

public sealed class ReportRemoteAccessResultEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/devices/{id}/remote-access/result", HandleAsync)
            .WithName("ReportRemoteAccessResult")
            .WithTags("Jobs")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromBody] JobRunReportDto<RemoteAccessResultDto> body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReportRemoteAccessResultCommand(id, body), cancellationToken);
        return result.ToHttpResult();
    }
}
