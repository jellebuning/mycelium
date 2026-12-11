using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Information.UpdateDeviceInformation;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Information.UpdateDeviceInformation;

public class UpdateDeviceInformationEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var body = new InformationDto();
        var request = new UpdateDeviceInformationCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<InformationDto>>(new InformationDto()));

        var result = await UpdateDeviceInformationEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<InformationDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var body = new InformationDto();
        var request = new UpdateDeviceInformationCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<InformationDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await UpdateDeviceInformationEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
