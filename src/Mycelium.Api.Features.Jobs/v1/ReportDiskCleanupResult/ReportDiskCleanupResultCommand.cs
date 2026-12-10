using Mediator;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportDiskCleanupResult;

public sealed record ReportDiskCleanupResultCommand(int DeviceId, JobRunReportDto<DiskCleanupResultDto> Report) : ICommand<Result<DiskCleanupRunDto>>;
