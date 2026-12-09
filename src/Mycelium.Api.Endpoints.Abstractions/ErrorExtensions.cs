using Microsoft.AspNetCore.Mvc;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Endpoints.Abstractions;

public static class ErrorExtensions
{
    extension(Error error)
    {
        public ProblemDetails CreateProblemDetails(int status) => new()
        {
            Title = error.Code,
            Detail = error.Description,
            Status = status
        };
    }
}
