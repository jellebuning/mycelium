using FluentValidation;

namespace Mycelium.Api.Features.Devices.v1.PingDevice;

public sealed class PingDeviceValidator : AbstractValidator<PingDeviceCommand>
{
    public PingDeviceValidator()
    {
        RuleFor(x => x.DeviceId)
            .GreaterThan(0).WithMessage("DeviceId must be greater than 0");
    }
}
