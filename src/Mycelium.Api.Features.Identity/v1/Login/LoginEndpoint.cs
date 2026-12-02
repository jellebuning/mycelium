using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Identity.v1.Login;

public sealed class LoginEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/users/sign_in", HandleAsync)
            .WithName("Login")
            .WithTags("Auth");
    }

    internal static async Task<IResult> HandleAsync([FromBody] LoginCommand command, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.ToHttpResult();
    }
}
