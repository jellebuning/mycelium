using System.Security.Claims;
using Mediator;
using Mycelium.Api.Authentication.Abstractions;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Dto.Auth;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.RefreshToken;

public sealed class RefreshTokenCommandHandler(IUserRepository users, IDeviceRepository devices, IUnitOfWork unitOfWork, ITokenGenerator tokenGenerator, TimeProvider timeProvider)
    : ICommandHandler<RefreshTokenCommand, Result<TokenDto>>
{
    public async ValueTask<Result<TokenDto>> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var principal = tokenGenerator.GetPrincipalFromExpiredToken(command.AccessToken);
        var claimId = principal.Claims.Single(c => c.Type == "Id").Value;
        var role = principal.Claims.Single(c => c.Type == ClaimTypes.Role).Value;

        switch (role)
        {
            case "Admin":
            case "User":
                var user = int.TryParse(claimId, out var userId) ? await users.GetByIdAsync(userId, cancellationToken) : null;
                if (user is null || !user.HasValidRefreshToken(command.RefreshToken, timeProvider.GetUtcNow().UtcDateTime))
                {
                    return Error.Validation("Auth.InvalidRefreshToken", "Invalid refresh token");
                }

                var userRefreshToken = tokenGenerator.GenerateRefreshToken();
                user.RotateRefreshToken(userRefreshToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return new TokenDto
                {
                    AccessToken = tokenGenerator.GenerateAccessToken(WithOrganisation(principal, user.OrganisationId)),
                    RefreshToken = userRefreshToken
                };

            case "Device":
                var device = int.TryParse(claimId, out var deviceId) ? await devices.GetByIdAsync(deviceId, cancellationToken) : null;
                if (device is null || !device.HasRefreshToken(command.RefreshToken))
                {
                    return Error.Validation("Auth.InvalidRefreshToken", "Invalid refresh token");
                }

                var deviceRefreshToken = tokenGenerator.GenerateRefreshToken();
                device.RotateRefreshToken(deviceRefreshToken);
                await unitOfWork.SaveChangesAsync(cancellationToken);
                return new TokenDto
                {
                    AccessToken = tokenGenerator.GenerateAccessToken(WithOrganisation(principal, device.OrganisationId)),
                    RefreshToken = deviceRefreshToken
                };

            default:
                throw new InvalidOperationException($"Invalid role '{role}' in refresh token claims.");
        }
    }

    private static IEnumerable<Claim> WithOrganisation(ClaimsPrincipal principal, int organisationId) =>
        principal.Claims
            .Where(claim => claim.Type != "OrganisationId")
            .Append(new Claim("OrganisationId", organisationId.ToString()));
}
