using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.v1.UpdateJobDefinition;

public sealed class UpdateJobDefinitionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/organisations/{organisationId}/jobs/{key}", HandleAsync)
            .WithName("UpdateJobDefinition")
            .WithTags("Jobs")
            .RequireAuthorization("User");
    }

    internal static async Task<IResult> HandleAsync([FromRoute] int organisationId, [FromRoute] string key, [FromBody] UpdateJobDefinitionRequest body, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateJobDefinitionCommand(organisationId, key, body), cancellationToken);
        return result.ToHttpResult();
    }
}
