using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;
using Mycelium.Contracts.DTO.Device.DiskCleanup;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.ReportDiskCleanupResult;

public class ReportDiskCleanupResultEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var body = new DiskCleanupResultDto(DateTime.UtcNow, DateTime.UtcNow, [], []);
        var request = new ReportDiskCleanupResultCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<DiskCleanupRunDto>>(new DiskCleanupRunDto(1, 5, DateTime.UtcNow, DateTime.UtcNow, 0, 0, 0, [], [])));

        var result = await ReportDiskCleanupResultEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<DiskCleanupRunDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var body = new DiskCleanupResultDto(DateTime.UtcNow, DateTime.UtcNow, [], []);
        var request = new ReportDiskCleanupResultCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<DiskCleanupRunDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await ReportDiskCleanupResultEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
