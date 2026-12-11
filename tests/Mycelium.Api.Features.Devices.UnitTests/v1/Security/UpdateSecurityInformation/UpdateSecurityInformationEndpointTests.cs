using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Devices.v1.Security.UpdateSecurityInformation;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.v1.Security.UpdateSecurityInformation;

public class UpdateSecurityInformationEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var body = new SecurityDto { LastSecurityScanDto = new LastSecurityScanDto() };
        var request = new UpdateSecurityInformationCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<SecurityDto>>(new SecurityDto { LastSecurityScanDto = new LastSecurityScanDto() }));

        var result = await UpdateSecurityInformationEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<SecurityDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var body = new SecurityDto { LastSecurityScanDto = new LastSecurityScanDto() };
        var request = new UpdateSecurityInformationCommand(5, body);
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<SecurityDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await UpdateSecurityInformationEndpoint.HandleAsync(5, body, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
