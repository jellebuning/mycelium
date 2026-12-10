using System.Security.Claims;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices;
using Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices.Dto;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Devices.GetAllDevices;

public class GetAllDevicesEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("Id", "7")]));
        var request = new GetAllDevicesQuery(7);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<DevicesResponse>>(new DevicesResponse()));

        var result = await GetAllDevicesEndpoint.HandleAsync(user, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<DevicesResponse>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("Id", "7")]));
        var request = new GetAllDevicesQuery(7);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<DevicesResponse>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await GetAllDevicesEndpoint.HandleAsync(user, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
