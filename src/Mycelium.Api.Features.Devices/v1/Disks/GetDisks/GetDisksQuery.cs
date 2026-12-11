using Mediator;
using Mycelium.Contracts.Dto.Device.Disks;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Disks.GetDisks;

public sealed record GetDisksQuery(int DeviceId) : IQuery<Result<List<DiskDto>>>;
