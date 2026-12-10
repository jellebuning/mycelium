using Mediator;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ClaimJobRun;

public sealed record ClaimJobRunCommand(int DeviceId, string Key, int RunId) : ICommand<Result<RunJobMessage>>;
