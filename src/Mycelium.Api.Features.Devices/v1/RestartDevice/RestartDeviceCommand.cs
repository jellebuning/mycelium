using Mediator;
using Mycelium.Contracts.Dto.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.RestartDevice;

public sealed record RestartDeviceCommand(int DeviceId) : ICommand<Result<DeviceCommandDto>>;
