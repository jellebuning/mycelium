using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.SetJobOverride;

public sealed record SetJobOverrideCommand(int DeviceId, string Key, SetJobOverrideRequest Request) : ICommand<Result<JobDefinitionDto>>;
