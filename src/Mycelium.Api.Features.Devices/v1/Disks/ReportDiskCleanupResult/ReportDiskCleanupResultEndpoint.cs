using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Devices.v1.Disks.ReportDiskCleanupResult;

public sealed class ReportDiskCleanupResultEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/devices/{id}/disk-cleanup/result", HandleAsync)
            .WithName("ReportDiskCleanupResult")
            .WithTags("Devices")
            .RequireAuthorization("Device");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int id, [FromBody] JobRunReportDto<DiskCleanupResultDto> body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReportDiskCleanupResultCommand(id, body), cancellationToken);
        return result.ToHttpResult();
    }
}
