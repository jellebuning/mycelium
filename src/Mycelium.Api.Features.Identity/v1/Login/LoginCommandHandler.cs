using System.Security.Claims;
using Mediator;
using Mycelium.Api.Authentication.Abstractions;
using Mycelium.Api.Features.Identity.Dto;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.Login;

public sealed class LoginCommandHandler(IUserRepository users, IUnitOfWork unitOfWork, ITokenGenerator tokenGenerator, IPasswordHasher passwordHasher)
    : ICommandHandler<LoginCommand, Result<SignInResponse>>
{
    public async ValueTask<Result<SignInResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(command.Email, cancellationToken);

        if (user is null || !passwordHasher.Verify(command.Password, user.Password))
        {
            return Error.Unauthorized("Auth.InvalidCredentials", "Invalid login credentials");
        }

        var claims = new List<Claim> { new(ClaimTypes.Email, user.Email) };
        var authenticityToken = tokenGenerator.GenerateAccessToken(claims);
        user.IssueAuthenticityToken(authenticityToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SignInResponse
        {
            UserId = user.Id,
            OrganisationId = user.OrganisationId,
            AuthenticityToken = authenticityToken,
            TwoFactorToken = user.LastVerified is null ? user.TwoFactorToken : null
        };
    }
}
