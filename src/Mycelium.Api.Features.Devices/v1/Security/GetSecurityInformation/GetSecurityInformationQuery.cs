using Mediator;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Security.GetSecurityInformation;

public sealed record GetSecurityInformationQuery(int DeviceId) : IQuery<Result<SecurityDto>>;
