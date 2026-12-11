using Mediator;
using Mycelium.Contracts.Dto.Device.Security;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.Security.UpdateSecurityInformation;

public sealed record UpdateSecurityInformationCommand(int DeviceId, SecurityDto SecurityInfo) : ICommand<Result<SecurityDto>>;
