using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Contracts.UnitTests;

public class ResultExtensionsTests
{
    [Test]
    public void IsSuccess_ForAValue_IsTrueAndHasNoError()
    {
        Result<int> result = 42;

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Error, Is.Null);
    }

    [Test]
    public void IsSuccess_ForAnError_IsFalseAndExposesTheError()
    {
        var error = Error.NotFound("A.NotFound", "missing");
        Result<int> result = error;

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Is.SameAs(error));
    }

    [Test]
    public void IsSuccess_ForADefaultResult_IsFalse()
    {
        Result<string> result = default;

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Is.Null);
    }
}
