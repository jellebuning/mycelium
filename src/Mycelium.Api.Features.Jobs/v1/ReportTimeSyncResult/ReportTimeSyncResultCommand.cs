using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportTimeSyncResult;

public sealed record ReportTimeSyncResultCommand(int DeviceId, JobRunReportDto<TimeSyncResultDto> Report) : ICommand<Result<JobRunEnvelopeDto>>;
