using Mediator;
using Mycelium.Contracts.DTO.Device.Disks;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.GetDisks;

public sealed record GetDisksQuery(int DeviceId) : IQuery<Result<List<DiskDto>>>;
