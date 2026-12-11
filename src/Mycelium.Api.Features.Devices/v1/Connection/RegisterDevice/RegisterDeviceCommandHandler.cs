using System.Security.Claims;
using Mediator;
using Mycelium.Api.Authentication.Abstractions;
using Mycelium.Api.Persistence.Abstractions;
using Mycelium.Api.Persistence.Abstractions.Repositories;
using Mycelium.Api.Persistence.Entities;
using Mycelium.Contracts.Dto.Device.Registration;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Connection.RegisterDevice;

public sealed class RegisterDeviceCommandHandler(IOrganisationRepository organisations, IUnitOfWork unitOfWork, ITokenGenerator tokenGenerator, TimeProvider timeProvider)
    : ICommandHandler<RegisterDeviceCommand, Result<DeviceTokenResponse>>
{
    public async ValueTask<Result<DeviceTokenResponse>> Handle(RegisterDeviceCommand command, CancellationToken cancellationToken)
    {
        var organisation = await organisations.GetByHashAsync(command.OrganisationHash, cancellationToken);

        if (organisation is null)
        {
            return Error.NotFound("Organisation.NotFound", "Organisation not found");
        }

        var refreshToken = tokenGenerator.GenerateRefreshToken();
        var device = Device.Register(command.Name, refreshToken, timeProvider.GetUtcNow().UtcDateTime);
        organisation.AddDevice(device);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var claims = new List<Claim>
        {
            new("Id", device.Id.ToString()),
            new("Name", device.Name),
            new("OrganisationId", organisation.Id.ToString()),
            new(ClaimTypes.Role, "Device"),
        };

        return new DeviceTokenResponse
        {
            Id = device.Id,
            OrganisationId = organisation.Id,
            AccessToken = tokenGenerator.GenerateAccessToken(claims),
            RefreshToken = refreshToken,
        };
    }
}
