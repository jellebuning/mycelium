using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportSecurityScanResult;

public sealed record ReportSecurityScanResultCommand(int DeviceId, JobRunReportDto<SecurityScanResultDto> Report) : ICommand<Result<JobRunEnvelopeDto>>;
