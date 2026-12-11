using Mediator;
using Mycelium.Contracts.Dto.Device.Activity;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Connection.PingDevice;

public sealed record PingDeviceCommand(int DeviceId) : ICommand<Result<DevicePingDto>>;
