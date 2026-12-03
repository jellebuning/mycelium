using Mediator;
using Mycelium.Api.Authentication.Abstractions;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.User;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.Register;

public sealed class RegisterUserCommandHandler(IUserRepository users, IOrganisationRepository organisations, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, ITotpService totpService) : ICommandHandler<RegisterUserCommand, Result<UserDto>>
{
    public async ValueTask<Result<UserDto>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var emailInUse = await users.ExistsByEmailAsync(command.Email, cancellationToken);
        if (emailInUse)
        {
            return Error.Forbidden("User.EmailInUse", "Email already in use");
        }

        var user = User.Register(command.Email, passwordHasher.Hash(command.Password), totpService.GenerateSecret());
        var organisation = Organisation.CreateFor(user);

        await organisations.AddAsync(organisation, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.OrganisationId, user.Email);
    }
}
