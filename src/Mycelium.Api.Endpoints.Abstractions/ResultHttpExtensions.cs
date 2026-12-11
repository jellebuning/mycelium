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

    private static IResult ToProblem(Error error)
    {
        if (error is { Type: ErrorType.Validation, FieldErrors: not null })
        {
            return TypedResults.ValidationProblem(
                new Dictionary<string, string[]>(error.FieldErrors),
                detail: error.Description,
                title: error.Code
            );
        }

        // Always TypedResults.Problem (not NotFound/Conflict): it goes through IProblemDetailsService, which adds the traceId.
        return TypedResults.Problem(error.CreateProblemDetails());
    }
}
