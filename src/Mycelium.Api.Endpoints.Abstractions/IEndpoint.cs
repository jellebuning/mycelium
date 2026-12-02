using Asp.Versioning;
using Microsoft.AspNetCore.Routing;

namespace Mycelium.Api.Endpoints.Abstractions;

public interface IEndpoint
{
    ApiVersion Version => new(1, 0);

    void MapEndpoint(IEndpointRouteBuilder app);
}
