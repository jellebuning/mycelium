using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Identity.v1.VerifyTotp;

public sealed class VerifyTotpEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/users/verify", HandleAsync)
            .WithName("VerifyTotp")
            .WithTags("Auth");
    }

    internal static async Task<IResult> HandleAsync([FromBody] VerifyTotpCommand command, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.ToHttpResult();
    }
}
