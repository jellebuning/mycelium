using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ClearJobOverride;

public sealed record ClearJobOverrideCommand(int DeviceId, string Key) : ICommand<Result<JobDefinitionDto>>;
