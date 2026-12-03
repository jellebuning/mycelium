using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Organisations.v1.GetAll;

public sealed class GetAllOrganisationsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/organisations", HandleAsync)
            .WithName("GetAllOrganisations")
            .WithTags("Organisations")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync([FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllOrganisationsQuery(), cancellationToken);
        return result.ToHttpResult();
    }
}
