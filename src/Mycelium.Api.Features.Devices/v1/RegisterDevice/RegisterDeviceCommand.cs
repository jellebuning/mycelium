using Mediator;
using Mycelium.Contracts.DTO.Device.Registration;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.RegisterDevice;

public sealed record RegisterDeviceCommand(Guid OrganisationHash, string Name) : ICommand<Result<DeviceTokenResponse>>;
