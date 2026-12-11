using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportRemoteAccessResult;

public sealed record ReportRemoteAccessResultCommand(int DeviceId, JobRunReportDto<RemoteAccessResultDto> Report) : ICommand<Result<JobRunEnvelopeDto>>;
