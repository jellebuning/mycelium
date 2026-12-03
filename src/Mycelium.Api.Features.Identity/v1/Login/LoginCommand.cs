using Mediator;
using Mycelium.Api.Features.Identity.Dto;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Identity.v1.Login;

public sealed record LoginCommand(string Email, string Password) : ICommand<Result<SignInResponse>>;
