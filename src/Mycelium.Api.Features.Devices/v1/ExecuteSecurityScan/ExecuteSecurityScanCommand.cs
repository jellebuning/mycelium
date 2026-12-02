using Mediator;
using Mycelium.Contracts.DTO.Device.Commands;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.ExecuteSecurityScan;

public sealed record ExecuteSecurityScanCommand(int DeviceId) : ICommand<Result<DeviceCommandDto>>;
