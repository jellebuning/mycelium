using Microsoft.AspNetCore.Mvc;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Endpoints.Abstractions;

public static class ErrorExtensions
{
    public static ProblemDetails CreateProblemDetails(this Error error, int status) => new()
    {
        Title = error.Code,
        Detail = error.Description,
        Status = status
    };
}
