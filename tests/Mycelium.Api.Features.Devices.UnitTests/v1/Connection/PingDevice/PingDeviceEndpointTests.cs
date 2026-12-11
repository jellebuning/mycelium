using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Connection.PingDevice;
using Mycelium.Contracts.Dto.Device.Activity;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Connection.PingDevice;

public class PingDeviceEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new PingDeviceCommand(5);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<DevicePingDto>>(new DevicePingDto(5, DateTime.UtcNow)));

        var result = await PingDeviceEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<DevicePingDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new PingDeviceCommand(5);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<DevicePingDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await PingDeviceEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
