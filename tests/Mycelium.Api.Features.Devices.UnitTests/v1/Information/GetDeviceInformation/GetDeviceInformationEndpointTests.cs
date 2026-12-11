using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Information.GetDeviceInformation;
using Mycelium.Contracts.Dto.Device.Information;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Information.GetDeviceInformation;

public class GetDeviceInformationEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetDeviceInformationQuery(5);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<InformationDto>>(new InformationDto()));

        var result = await GetDeviceInformationEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<InformationDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetDeviceInformationQuery(5);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<InformationDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await GetDeviceInformationEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
