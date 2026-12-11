using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Endpoints.Abstractions;

public static class ErrorExtensions
{
    extension(Error error)
    {
        public ProblemDetails CreateProblemDetails() => new()
        {
            Title = error.Code,
            Detail = error.Description,
            Status = error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            }
        };
    }
}
