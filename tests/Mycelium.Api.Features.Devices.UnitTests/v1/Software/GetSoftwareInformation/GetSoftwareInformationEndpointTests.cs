using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Software.GetSoftwareInformation;
using Mycelium.Contracts.Dto.Device.Software;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Software.GetSoftwareInformation;

public class GetSoftwareInformationEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetSoftwareInformationQuery(5);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<List<SoftwareDto>>>(new List<SoftwareDto>()));

        var result = await GetSoftwareInformationEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<List<SoftwareDto>>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var request = new GetSoftwareInformationQuery(5);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<List<SoftwareDto>>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await GetSoftwareInformationEndpoint.HandleAsync(5, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
