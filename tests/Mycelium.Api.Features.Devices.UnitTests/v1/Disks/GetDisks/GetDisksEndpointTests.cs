using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Disks.GetDisks;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Disks.GetDisks;

public class GetDisksEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetDisksQuery(5);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<List<DiskDto>>>(new List<DiskDto>()));

        var result = await GetDisksEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<List<DiskDto>>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetDisksQuery(5);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<List<DiskDto>>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await GetDisksEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
