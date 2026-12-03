using FluentValidation;
using FluentValidation.Results;
using Mediator;
using Mycelium.Api.Endpoints.Pipelines;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Endpoints.UnitTests.Pipelines;

public class ValidationBehaviorTests
{
    public record TestMessage(string Name) : IMessage;

    [Test]
    public async Task Handle_WithNoValidators_CallsNext()
    {
        var behavior = new ValidationBehavior<TestMessage, Result<int>>([]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestMessage("value"), (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult<Result<int>>(1);
        }, CancellationToken.None);

        Assert.That(nextCalled, Is.True);
        Assert.That(response.IsSuccess, Is.True);
    }

    [Test]
    public async Task Handle_WithNoValidationFailures_CallsNext()
    {
        var behavior = new ValidationBehavior<TestMessage, Result<int>>([CreateValidator()]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestMessage("value"), (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult<Result<int>>(1);
        }, CancellationToken.None);

        Assert.That(nextCalled, Is.True);
        Assert.That(response.IsSuccess, Is.True);
    }

    [Test]
    public async Task Handle_WithValidationFailures_ReturnsAValidationErrorWithoutCallingNext()
    {
        var behavior = new ValidationBehavior<TestMessage, Result<int>>([CreateValidator(new ValidationFailure("Name", "Name is required"))]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestMessage(""), (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult<Result<int>>(1);
        }, CancellationToken.None);

        Assert.That(nextCalled, Is.False);
        Assert.That(response.IsSuccess, Is.False);
        Assert.That(response.Error!.Type, Is.EqualTo(ErrorType.Validation));
        Assert.That(response.Error!.Code, Is.EqualTo("Validation.Failed"));
        Assert.That(response.Error!.FieldErrors!["Name"], Is.EqualTo(new[] { "Name is required" }));
    }

    [Test]
    public async Task Handle_WithFailuresFromMultipleValidators_GroupsThemPerProperty()
    {
        var behavior = new ValidationBehavior<TestMessage, Result<int>>(
        [
            CreateValidator(new ValidationFailure("Name", "error one")),
            CreateValidator(new ValidationFailure("Name", "error two"), new ValidationFailure("Other", "error three"))
        ]);

        var response = await behavior.Handle(new TestMessage(""), (_, _) =>
            ValueTask.FromResult<Result<int>>(1), CancellationToken.None);

        Assert.That(response.Error!.FieldErrors!["Name"], Is.EqualTo(new[] { "error one", "error two" }));
        Assert.That(response.Error!.FieldErrors!["Other"], Is.EqualTo(new[] { "error three" }));
    }

    [Test]
    public async Task Handle_WithAFailureCarryingAnError_ReturnsThatErrorWithoutCallingNext()
    {
        var error = Error.Forbidden("Device.AccessDenied", "No access to other devices");
        var behavior = new ValidationBehavior<TestMessage, Result<int>>([CreateValidator(new ValidationFailure("Name", "No access") { CustomState = error })]);
        var nextCalled = false;

        var response = await behavior.Handle(new TestMessage(""), (_, _) =>
        {
            nextCalled = true;
            return ValueTask.FromResult<Result<int>>(1);
        }, CancellationToken.None);

        Assert.That(nextCalled, Is.False);
        Assert.That(response.Error, Is.EqualTo(error));
    }

    private static IValidator<TestMessage> CreateValidator(params ValidationFailure[] failures)
    {
        var validator = Substitute.For<IValidator<TestMessage>>();
        validator.ValidateAsync(Arg.Any<IValidationContext>(), Arg.Any<CancellationToken>())
            .Returns(new ValidationResult(failures));
        return validator;
    }
}
