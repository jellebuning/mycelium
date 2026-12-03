using Mediator;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.VerifyTotp;

public sealed record VerifyTotpCommand(int UserId, string AuthenticityToken, string OtpAttempt) : ICommand<Result<TokenDto>>;
