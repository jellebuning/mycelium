using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.Disks.UpdateDisks;

public sealed class UpdateDisksValidator : AbstractValidator<UpdateDisksCommand>
{
    public UpdateDisksValidator(IHttpContextAccessor httpContextAccessor)
    {
        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);
    }
}
