using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.Software.UpdateSoftwareInformation;

public sealed class UpdateSoftwareInformationValidator : AbstractValidator<UpdateSoftwareInformationCommand>
{
    public UpdateSoftwareInformationValidator(IHttpContextAccessor httpContextAccessor)
    {
        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);
    }
}
