using Mycelium.Api.Features.Jobs.UnitTests.TestSupport;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Jobs.v1.ReportDiskCleanupResult;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Jobs.UnitTests.v1.ReportDiskCleanupResult;

public class ReportDiskCleanupResultEndpointTests
{
    private static JobRunReportDto<DiskCleanupResultDto> Body() =>
        new(null, DateTime.UtcNow, DateTime.UtcNow, new DiskCleanupResultDto([]));

    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var body = Body();
        var request = new ReportDiskCleanupResultCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<DiskCleanupRunDto>>(
            new DiskCleanupRunDto(1, 5, DateTime.UtcNow, DateTime.UtcNow, JobRunStatus.Succeeded, null, 0, 0, 0, [])));

        var result = await ReportDiskCleanupResultEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<DiskCleanupRunDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var body = Body();
        var request = new ReportDiskCleanupResultCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<DiskCleanupRunDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await ReportDiskCleanupResultEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
