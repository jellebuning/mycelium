using Mediator;
using Mycelium.Contracts.Dto.Device.Registration;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Connection.RegisterDevice;

public sealed record RegisterDeviceCommand(Guid OrganisationHash, string Name) : ICommand<Result<DeviceTokenResponse>>;
