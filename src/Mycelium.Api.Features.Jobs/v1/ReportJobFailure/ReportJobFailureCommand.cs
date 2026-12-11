using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportJobFailure;

public sealed record ReportJobFailureCommand(int DeviceId, string Key, JobRunEnvelopeDto Envelope) : ICommand<Result<JobRunEnvelopeDto>>;
