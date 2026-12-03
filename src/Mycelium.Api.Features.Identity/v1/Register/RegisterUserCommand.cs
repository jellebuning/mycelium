using Mediator;
using Mycelium.Contracts.Dto.User;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.Register;

public sealed record RegisterUserCommand(string Email, string Password) : ICommand<Result<UserDto>>;
