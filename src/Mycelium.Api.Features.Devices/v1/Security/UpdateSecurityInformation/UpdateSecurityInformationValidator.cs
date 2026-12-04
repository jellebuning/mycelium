using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.Security.UpdateSecurityInformation;

public sealed class UpdateSecurityInformationValidator : AbstractValidator<UpdateSecurityInformationCommand>
{
    public UpdateSecurityInformationValidator(IHttpContextAccessor httpContextAccessor)
    {
        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);
    }
}
