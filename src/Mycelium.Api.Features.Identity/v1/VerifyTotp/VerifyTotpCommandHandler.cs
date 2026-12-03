using System.Security.Claims;
using Mediator;
using Mycelium.Api.Authentication.Abstractions;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.VerifyTotp;

public sealed class VerifyTotpCommandHandler(IUserRepository users, IUnitOfWork unitOfWork, ITokenGenerator tokenGenerator, ITotpService totpService, TimeProvider timeProvider)
    : ICommandHandler<VerifyTotpCommand, Result<TokenDto>>
{
    public async ValueTask<Result<TokenDto>> Handle(VerifyTotpCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(command.UserId, cancellationToken);
        if (user is null)
        {
            return Error.Validation("Auth.InvalidUserId", "Invalid user id");
        }

        if (user.AuthenticityToken != command.AuthenticityToken)
        {
            return Error.Unauthorized("Auth.InvalidAuthenticityToken", "Invalid authenticity token");
        }

        if (user.TwoFactorToken is null || !totpService.Verify(user.TwoFactorToken, command.OtpAttempt))
        {
            return Error.Unauthorized("Auth.InvalidAuthenticatorCode", "Invalid authenticator code");
        }

        var claims = new List<Claim>
        {
            new("Id", user.Id.ToString()),
            new("OrganisationId", user.OrganisationId.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Type.ToString()),
        };

        var refreshToken = tokenGenerator.GenerateRefreshToken();
        user.CompleteVerification(refreshToken, timeProvider.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new TokenDto
        {
            AccessToken = tokenGenerator.GenerateAccessToken(claims),
            RefreshToken = refreshToken
        };
    }
}
