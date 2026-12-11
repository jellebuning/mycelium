using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Mycelium.Api.Endpoints.Abstractions;
using Mycelium.Contracts.Dto.Device.Registration;

namespace Mycelium.Api.Features.Devices.v1.Connection.RegisterDevice;

public sealed class RegisterDeviceEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/devices/register", HandleAsync)
            .WithName("RegisterDevice")
            .WithTags("Devices")
            .AllowAnonymous();
    }

    internal static async Task<IResult> HandleAsync([FromBody] RegisterDeviceRequest request, [FromServices] IMediator mediator, CancellationToken cancellationToken)
    {
        var command = new RegisterDeviceCommand(request.OrganisationHash, request.Name);
        var result = await mediator.Send(command, cancellationToken);
        return result.ToHttpResult();
    }
}
