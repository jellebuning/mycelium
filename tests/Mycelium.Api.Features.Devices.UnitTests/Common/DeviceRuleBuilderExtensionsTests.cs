using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;
using Mycelium.Contracts.Results;
using NSubstitute;
using NUnit.Framework;

namespace Mycelium.Api.Features.Devices.UnitTests.Common;

public class DeviceRuleBuilderExtensionsTests
{
    private sealed record TestCommand(int DeviceId);

    private sealed class TestValidator : AbstractValidator<TestCommand>
    {
        public TestValidator(IHttpContextAccessor httpContextAccessor) =>
            RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);
    }

    [Test]
    public void NoHttpContext_FailsWithUnauthorized()
    {
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns((HttpContext?)null);

        var result = new TestValidator(accessor).Validate(new TestCommand(1));

        Assert.That(ErrorOf(result).Type, Is.EqualTo(ErrorType.Unauthorized));
    }

    [Test]
    public void MissingIdClaim_FailsWithForbidden()
    {
        var result = new TestValidator(AccessorFor(new Claim("Name", "device"))).Validate(new TestCommand(1));

        Assert.That(ErrorOf(result).Type, Is.EqualTo(ErrorType.Forbidden));
    }

    [Test]
    public void NonNumericIdClaim_FailsWithForbidden()
    {
        var result = new TestValidator(AccessorFor(new Claim("Id", "not-a-number"))).Validate(new TestCommand(1));

        Assert.That(ErrorOf(result).Type, Is.EqualTo(ErrorType.Forbidden));
    }

    [Test]
    public void IdClaimOfAnotherDevice_FailsWithForbidden()
    {
        var result = new TestValidator(AccessorFor(new Claim("Id", "2"))).Validate(new TestCommand(1));

        Assert.That(ErrorOf(result).Type, Is.EqualTo(ErrorType.Forbidden));
    }

    [Test]
    public void IdClaimOfTheTargetDevice_IsValid()
    {
        var result = new TestValidator(AccessorFor(new Claim("Id", "1"))).Validate(new TestCommand(1));

        Assert.That(result.IsValid, Is.True);
    }

    private static IHttpContextAccessor AccessorFor(params Claim[] claims)
    {
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims)) });
        return accessor;
    }

    private static Error ErrorOf(FluentValidation.Results.ValidationResult result) =>
        (Error)result.Errors.Single().CustomState;
}
