using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.Connection.PingDevice;

public sealed class PingDeviceValidator : AbstractValidator<PingDeviceCommand>
{
    public PingDeviceValidator(IHttpContextAccessor httpContextAccessor)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);

        RuleFor(x => x.DeviceId)
            .GreaterThan(0).WithMessage("DeviceId must be greater than 0");
    }
}
