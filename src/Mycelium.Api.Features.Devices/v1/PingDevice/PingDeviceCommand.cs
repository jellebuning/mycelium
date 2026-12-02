using Mediator;
using Mycelium.Contracts.DTO.Device.Activity;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.PingDevice;

public sealed record PingDeviceCommand(int DeviceId) : ICommand<Result<DevicePingDto>>;
