using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.RunJob;

public sealed record RunJobCommand(int DeviceId, string Key) : ICommand<Result<JobRunStartedDto>>;
