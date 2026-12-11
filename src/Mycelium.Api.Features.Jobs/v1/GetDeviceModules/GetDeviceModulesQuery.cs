using Mediator;
using Mycelium.Contracts.Dto.Device.Jobs;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Jobs.v1.GetDeviceModules;

public sealed record GetDeviceModulesQuery(int DeviceId) : IQuery<Result<List<ModuleStatusDto>>>;
