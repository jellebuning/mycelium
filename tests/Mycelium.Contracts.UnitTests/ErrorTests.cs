using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Contracts.UnitTests;

public class ErrorTests
{
    [Test]
    public void Factories_SetTheTypeCodeAndDescription()
    {
        Assert.That(Error.NotFound("A.NotFound", "missing"), Is.EqualTo(new Error("A.NotFound", "missing", ErrorType.NotFound)));
        Assert.That(Error.Unauthorized("A.Unauthorized", "who").Type, Is.EqualTo(ErrorType.Unauthorized));
        Assert.That(Error.Forbidden("A.Forbidden", "no").Type, Is.EqualTo(ErrorType.Forbidden));
        Assert.That(Error.Conflict("A.Conflict", "clash").Type, Is.EqualTo(ErrorType.Conflict));
        Assert.That(Error.Failure("A.Failure", "boom").Type, Is.EqualTo(ErrorType.Failure));
    }

    [Test]
    public void Validation_CarriesFieldErrors()
    {
        var fieldErrors = new Dictionary<string, string[]> { ["Name"] = ["Name is required"] };

        var error = Error.Validation("Validation.Failed", "invalid", fieldErrors);

        Assert.That(error.Type, Is.EqualTo(ErrorType.Validation));
        Assert.That(error.FieldErrors, Is.SameAs(fieldErrors));
    }

    [Test]
    public void NonValidationErrors_HaveNoFieldErrors()
    {
        Assert.That(Error.NotFound("A.NotFound", "missing").FieldErrors, Is.Null);
    }
}
