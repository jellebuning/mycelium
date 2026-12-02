using Mediator;
using Mycelium.Contracts.DTO.Device.Security;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.v1.UpdateSecurityInformation;

public sealed record UpdateSecurityInformationCommand(int DeviceId, SecurityDto SecurityInfo) : ICommand<Result<SecurityDto>>;
