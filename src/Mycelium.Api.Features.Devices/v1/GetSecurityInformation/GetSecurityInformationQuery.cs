using Mediator;
using Mycelium.Contracts.DTO.Device.Security;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.GetSecurityInformation;

public sealed record GetSecurityInformationQuery(int DeviceId) : IQuery<Result<SecurityDto>>;
