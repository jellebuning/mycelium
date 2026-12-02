using System.Security.Claims;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.DiskCleanup;
using Mycelium.Contracts.DTO.Device.Commands;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.DiskCleanup;

public class DiskCleanupEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("Id", "7")]));
        var body = new DiskCleanupRequest(48, 14);
        var request = new DiskCleanupCommand(5, 7, 48, 14);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<DeviceCommandDto>>(new DeviceCommandDto(5, DateTime.UtcNow)));

        var result = await DiskCleanupEndpoint.HandleAsync(5, user, body, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<DeviceCommandDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("Id", "7")]));
        var body = new DiskCleanupRequest(48, 14);
        var request = new DiskCleanupCommand(5, 7, 48, 14);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<DeviceCommandDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await DiskCleanupEndpoint.HandleAsync(5, user, body, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
