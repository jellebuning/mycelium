using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Identity.Dto;
using Mycelium.Api.Features.Identity.v1.Login;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Identity.UnitTests.v1.Login;

public class LoginEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var command = new LoginCommand("alice@example.com", "password");
        var request = command;
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<SignInResponse>>(new SignInResponse { UserId = 1, OrganisationId = 1, AuthenticityToken = "token" }));

        var result = await LoginEndpoint.HandleAsync(command, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<SignInResponse>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var command = new LoginCommand("alice@example.com", "password");
        var request = command;
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<SignInResponse>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await LoginEndpoint.HandleAsync(command, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
