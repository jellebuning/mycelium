using Mediator;
using Microsoft.Extensions.Logging.Abstractions;
using Mycelium.Api.Endpoints.Pipelines;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Endpoints.UnitTests.Pipelines;

public class UnhandledExceptionBehaviorTests
{
    public record TestMessage : IMessage;

    private readonly UnhandledExceptionBehavior<TestMessage, Result<int>> behavior =
        new(NullLogger<UnhandledExceptionBehavior<TestMessage, Result<int>>>.Instance);

    [Test]
    public async Task Handle_WhenNextSucceeds_ReturnsTheResponse()
    {
        var response = await behavior.Handle(new TestMessage(), (_, _) =>
            ValueTask.FromResult<Result<int>>(42), CancellationToken.None);

        Assert.That(response.IsSuccess, Is.True);
        Assert.That(response.Value, Is.EqualTo(42));
    }

    [Test]
    public async Task Handle_WhenNextReturnsAnError_PassesItThrough()
    {
        var error = Error.NotFound("A.NotFound", "missing");

        var response = await behavior.Handle(new TestMessage(), (_, _) =>
            ValueTask.FromResult<Result<int>>(error), CancellationToken.None);

        Assert.That(response.Error, Is.SameAs(error));
    }

    [Test]
    public async Task Handle_WhenNextThrows_ReturnsAnUnexpectedFailure()
    {
        var response = await behavior.Handle(new TestMessage(), (_, _) =>
            throw new InvalidOperationException("boom"), CancellationToken.None);

        Assert.That(response.IsSuccess, Is.False);
        Assert.That(response.Error!.Type, Is.EqualTo(ErrorType.Failure));
        Assert.That(response.Error!.Code, Is.EqualTo("Unexpected"));
        Assert.That(response.Error!.Description, Does.Not.Contain("boom"));
    }
}
