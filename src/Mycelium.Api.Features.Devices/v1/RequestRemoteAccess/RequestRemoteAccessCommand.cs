using Mediator;
using Mycelium.Contracts.Dto.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.RequestRemoteAccess;

public sealed record RequestRemoteAccessCommand(int DeviceId) : ICommand<Result<DeviceCommandDto>>;
