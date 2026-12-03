using Mediator;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;

public sealed record ReportDiskCleanupResultCommand(int DeviceId, DiskCleanupResultDto Report) : ICommand<Result<DiskCleanupRunDto>>;
