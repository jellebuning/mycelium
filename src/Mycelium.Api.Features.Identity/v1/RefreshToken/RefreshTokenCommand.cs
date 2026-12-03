using Mediator;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.RefreshToken;

public sealed record RefreshTokenCommand(string AccessToken, string RefreshToken) : ICommand<Result<TokenDto>>;
