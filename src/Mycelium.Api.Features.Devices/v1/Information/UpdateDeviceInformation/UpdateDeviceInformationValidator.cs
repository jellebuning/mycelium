using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.Information.UpdateDeviceInformation;

public sealed class UpdateDeviceInformationValidator : AbstractValidator<UpdateDeviceInformationCommand>
{
    public UpdateDeviceInformationValidator(IHttpContextAccessor httpContextAccessor)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);

        RuleFor(x => x.DeviceId)
            .GreaterThan(0).WithMessage("DeviceId must be greater than 0");

        RuleFor(x => x.DeviceInfo)
            .NotNull().WithMessage("DeviceInfo is required");
    }
}
