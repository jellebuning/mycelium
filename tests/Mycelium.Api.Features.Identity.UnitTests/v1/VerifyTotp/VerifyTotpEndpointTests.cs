using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Identity.v1.VerifyTotp;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Identity.UnitTests.v1.VerifyTotp;

public class VerifyTotpEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var command = new VerifyTotpCommand(1, "token", "123456");
        var request = command;
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<TokenDto>>(new TokenDto { AccessToken = "access", RefreshToken = "refresh" }));

        var result = await VerifyTotpEndpoint.HandleAsync(command, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<TokenDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var command = new VerifyTotpCommand(1, "token", "123456");
        var request = command;
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<TokenDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await VerifyTotpEndpoint.HandleAsync(command, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
