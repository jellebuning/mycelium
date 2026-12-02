using Mediator;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.GetAll;

public sealed record GetAllDevicesQuery(int UserId) : IQuery<Result<DevicesResponse>>;
