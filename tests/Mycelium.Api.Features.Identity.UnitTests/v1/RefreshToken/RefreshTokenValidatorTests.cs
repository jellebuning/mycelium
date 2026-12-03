using Mycelium.Api.Features.Identity.v1.RefreshToken;
using NUnit.Framework;

namespace Mycelium.Api.Features.Identity.UnitTests.v1.RefreshToken;

public class RefreshTokenValidatorTests
{
    private readonly RefreshTokenValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_ShouldHaveNoErrors()
    {
        var result = _validator.Validate(new RefreshTokenCommand("access", "refresh"));

        Assert.That(result.IsValid, Is.True);
    }

    [Test]
    public void Validate_EmptyAccessToken_ShouldHaveError()
    {
        var result = _validator.Validate(new RefreshTokenCommand("", "refresh"));

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors.Any(e => e.PropertyName == "AccessToken"), Is.True);
    }

    [Test]
    public void Validate_EmptyRefreshToken_ShouldHaveError()
    {
        var result = _validator.Validate(new RefreshTokenCommand("access", ""));

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors.Any(e => e.PropertyName == "RefreshToken"), Is.True);
    }
}
