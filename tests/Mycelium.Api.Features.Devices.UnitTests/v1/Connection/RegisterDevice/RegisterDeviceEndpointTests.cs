using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Connection.RegisterDevice;
using Mycelium.Contracts.Dto.Device.Registration;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Connection.RegisterDevice;

public class RegisterDeviceEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var hash = Guid.NewGuid();
        var body = new RegisterDeviceRequest { OrganisationHash = hash, Name = "Laptop" };
        var request = new RegisterDeviceCommand(hash, "Laptop");
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<DeviceTokenResponse>>(new DeviceTokenResponse { Id = 1, OrganisationId = 1, AccessToken = "access", RefreshToken = "refresh" }));

        var result = await RegisterDeviceEndpoint.HandleAsync(body, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<DeviceTokenResponse>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var hash = Guid.NewGuid();
        var body = new RegisterDeviceRequest { OrganisationHash = hash, Name = "Laptop" };
        var request = new RegisterDeviceCommand(hash, "Laptop");
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<DeviceTokenResponse>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await RegisterDeviceEndpoint.HandleAsync(body, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
