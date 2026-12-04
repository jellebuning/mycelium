using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;

namespace Mycelium.Api.Features.Jobs.v1.ListJobDefinitions;

public sealed class ListJobDefinitionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/organisations/{organisationId}/jobs", HandleAsync)
            .WithName("ListJobDefinitions")
            .WithTags("Jobs")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int organisationId, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListJobDefinitionsQuery(organisationId), cancellationToken);
        return result.ToHttpResult();
    }
}
