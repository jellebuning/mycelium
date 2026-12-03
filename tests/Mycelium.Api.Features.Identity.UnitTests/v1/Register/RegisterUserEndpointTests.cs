using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Mycelium.Api.Features.Identity.v1.Register;
using Mycelium.Contracts.Dto.User;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Identity.UnitTests.v1.Register;

public class RegisterUserEndpointTests
{
    [Test]
    public async Task HandleAsync_ForwardsTheRequestToTheMediatorAndReturnsTheValue()
    {
        var mediator = Substitute.For<IMediator>();
        var command = new RegisterUserCommand("alice@example.com", "password");
        var request = command;
        mediator.Send(request, Arg.Any<CancellationToken>()).Returns(new ValueTask<Result<UserDto>>(new UserDto(1, 1, "alice@example.com")));

        var result = await RegisterUserEndpoint.HandleAsync(command, mediator, CancellationToken.None);

        await mediator.Received(1).Send(request, Arg.Any<CancellationToken>());
        Assert.That(result, Is.InstanceOf<JsonHttpResult<UserDto>>());
    }

    [Test]
    public async Task HandleAsync_WhenTheHandlerFails_MapsTheErrorToAProblemResponse()
    {
        var mediator = Substitute.For<IMediator>();
        var command = new RegisterUserCommand("alice@example.com", "password");
        var request = command;
        mediator.Send(request, Arg.Any<CancellationToken>())
            .Returns(new ValueTask<Result<UserDto>>(Error.NotFound("Test.NotFound", "missing")));

        var result = await RegisterUserEndpoint.HandleAsync(command, mediator, CancellationToken.None);

        Assert.That(((IStatusCodeHttpResult)result).StatusCode, Is.EqualTo(StatusCodes.Status404NotFound));
    }
}
