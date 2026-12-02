using Mediator;
using Mycelium.Contracts.DTO.Device.Disks;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.UpdateDisks;

public sealed record UpdateDisksCommand(int DeviceId, List<DiskDto> Disks) : ICommand<Result<List<DiskDto>>>;
