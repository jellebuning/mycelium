using Mediator;
using Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices.Dto;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Devices.GetAllDevices;

public sealed record GetAllDevicesQuery(int UserId) : IQuery<Result<DevicesResponse>>;
