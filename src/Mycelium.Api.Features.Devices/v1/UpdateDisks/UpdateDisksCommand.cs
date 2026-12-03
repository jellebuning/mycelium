using Mediator;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.UpdateDisks;

public sealed record UpdateDisksCommand(int DeviceId, List<DiskDto> Disks) : ICommand<Result<List<DiskDto>>>;
