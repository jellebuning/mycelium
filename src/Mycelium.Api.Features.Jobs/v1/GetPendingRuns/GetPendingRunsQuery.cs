using Mediator;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.GetPendingRuns;

public sealed record GetPendingRunsQuery(int DeviceId) : IQuery<Result<List<RunJobMessage>>>;
