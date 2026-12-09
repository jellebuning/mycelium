using Microsoft.AspNetCore.Http;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Endpoints.Abstractions;

public static class ResultHttpExtensions
{
    extension<T>(Result<T> result)
    {
        public IResult ToHttpResult(int statusCode = StatusCodes.Status200OK) =>
            result switch
            {
                Error error => ToProblem(error),
                T value => TypedResults.Json(value, statusCode: statusCode),
                _ => throw new InvalidOperationException("A default result holds neither a value nor an error.")
            };
    }

    private static IResult ToProblem(Error error) =>
        error.Type switch
        {
            ErrorType.Validation when error.FieldErrors is not null => TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(error.FieldErrors),
                error.Description,
                title: error.Code),
            ErrorType.Validation => TypedResults.Problem(error.CreateProblemDetails(StatusCodes.Status400BadRequest)),
            ErrorType.NotFound => TypedResults.NotFound(error.CreateProblemDetails(StatusCodes.Status404NotFound)),
            ErrorType.Unauthorized => TypedResults.Problem(error.CreateProblemDetails(StatusCodes.Status401Unauthorized)),
            ErrorType.Conflict => TypedResults.Conflict(error.CreateProblemDetails(StatusCodes.Status409Conflict)),
            ErrorType.Forbidden => TypedResults.Problem(error.CreateProblemDetails(StatusCodes.Status403Forbidden)),
            ErrorType.Failure or _ => TypedResults.Problem(error.CreateProblemDetails(StatusCodes.Status500InternalServerError))
        };
}
