using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportRestartResult;

public sealed record ReportRestartResultCommand(int DeviceId, JobRunReportDto<RestartResultDto> Report) : ICommand<Result<JobRunEnvelopeDto>>;
