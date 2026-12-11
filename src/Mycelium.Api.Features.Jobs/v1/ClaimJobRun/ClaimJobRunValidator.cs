using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Jobs.Common;

namespace Mycelium.Api.Features.Jobs.v1.ClaimJobRun;

public sealed class ClaimJobRunValidator : AbstractValidator<ClaimJobRunCommand>
{
    public ClaimJobRunValidator(IHttpContextAccessor httpContextAccessor)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);
    }
}
