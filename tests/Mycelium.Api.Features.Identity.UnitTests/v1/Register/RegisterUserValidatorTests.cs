using Mycelium.Api.Features.Identity.v1.Register;
using NUnit.Framework;

namespace Mycelium.Api.Features.Identity.UnitTests.v1.Register;

public class RegisterUserValidatorTests
{
    private readonly RegisterUserValidator _validator = new();

    [Test]
    public void Validate_ValidCommand_ShouldHaveNoErrors()
    {
        var result = _validator.Validate(new RegisterUserCommand("user@example.com", "password123"));

        Assert.That(result.IsValid, Is.True);
    }

    [TestCase("")]
    [TestCase("not-an-email")]
    public void Validate_InvalidEmail_ShouldHaveError(string email)
    {
        var result = _validator.Validate(new RegisterUserCommand(email, "password123"));

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors.Any(e => e.PropertyName == "Email"), Is.True);
    }

    [TestCase("")]
    [TestCase("short")]
    public void Validate_InvalidPassword_ShouldHaveError(string password)
    {
        var result = _validator.Validate(new RegisterUserCommand("user@example.com", password));

        Assert.That(result.IsValid, Is.False);
        Assert.That(result.Errors.Any(e => e.PropertyName == "Password"), Is.True);
    }
}
