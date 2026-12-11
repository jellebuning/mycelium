using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.ReportModuleStatus;

public sealed record ReportModuleStatusCommand(int DeviceId, string Key, ModuleStatusDto Status) : ICommand<Result<ModuleStatusDto>>;
