using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Results;
using NUnit.Framework;

namespace Mycelium.Api.Endpoints.UnitTests.Results;

public class ResultHttpExtensionsTests
{
    [Test]
    public void ToHttpResult_OnSuccess_ReturnsTheValueWithStatusOk()
    {
        Result<int> result = 42;

        var httpResult = result.ToHttpResult();

        Assert.That(httpResult, Is.InstanceOf<JsonHttpResult<int>>());
        var json = (JsonHttpResult<int>)httpResult;
        Assert.That(json.Value, Is.EqualTo(42));
        Assert.That(json.StatusCode, Is.EqualTo(StatusCodes.Status200OK));
    }

    [Test]
    public void ToHttpResult_OnSuccess_UsesTheRequestedStatusCode()
    {
        Result<int> result = 42;

        var httpResult = result.ToHttpResult(StatusCodes.Status201Created);

        Assert.That(((IStatusCodeHttpResult)httpResult).StatusCode, Is.EqualTo(StatusCodes.Status201Created));
    }

    [TestCase(ErrorType.Validation, StatusCodes.Status400BadRequest)]
    [TestCase(ErrorType.NotFound, StatusCodes.Status404NotFound)]
    [TestCase(ErrorType.Unauthorized, StatusCodes.Status401Unauthorized)]
    [TestCase(ErrorType.Forbidden, StatusCodes.Status403Forbidden)]
    [TestCase(ErrorType.Conflict, StatusCodes.Status409Conflict)]
    [TestCase(ErrorType.Failure, StatusCodes.Status500InternalServerError)]
    public void ToHttpResult_OnError_MapsTheErrorTypeToAStatusCode(ErrorType errorType, int expectedStatusCode)
    {
        Result<int> result = new Error("A.Code", "description", errorType);

        var httpResult = result.ToHttpResult();

        Assert.That(((IStatusCodeHttpResult)httpResult).StatusCode, Is.EqualTo(expectedStatusCode));
    }

    [Test]
    public void ToHttpResult_OnError_UsesTheCodeAsTitleAndTheDescriptionAsDetail()
    {
        Result<int> result = Error.NotFound("Device.NotFound", "Device with ID 3 was not found.");

        var httpResult = (ProblemHttpResult)result.ToHttpResult();

        Assert.That(httpResult.ProblemDetails.Title, Is.EqualTo("Device.NotFound"));
        Assert.That(httpResult.ProblemDetails.Detail, Is.EqualTo("Device with ID 3 was not found."));
        Assert.That(httpResult.StatusCode, Is.EqualTo(404));
    }

    [Test]
    public void ToHttpResult_OnValidationErrorWithFieldErrors_ReturnsAValidationProblem()
    {
        var fieldErrors = new Dictionary<string, string[]> { ["Name"] = ["Name is required"] };
        Result<int> result = Error.Validation("Validation.Failed", "invalid", fieldErrors);

        var httpResult = (ValidationProblem)result.ToHttpResult();

        Assert.That(httpResult.ProblemDetails.Errors["Name"], Is.EqualTo(new[] { "Name is required" }));
        Assert.That(httpResult.StatusCode, Is.EqualTo(StatusCodes.Status400BadRequest));
    }

    [Test]
    public void ToHttpResult_OnADefaultResult_Throws()
    {
        Result<int> result = default;

        Assert.Throws<InvalidOperationException>(() => result.ToHttpResult());
    }
}
