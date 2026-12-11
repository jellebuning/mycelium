using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.Common;

namespace Mycelium.Api.Features.Jobs.v1.ReportModuleStatus;

public sealed class ReportModuleStatusValidator : AbstractValidator<ReportModuleStatusCommand>
{
    public ReportModuleStatusValidator(IHttpContextAccessor httpContextAccessor)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);

        RuleFor(x => x.Key)
            .Must(key => JobCatalog.Find(key) is not null)
            .WithMessage("Unknown module");

        RuleFor(x => x.Status).NotNull().WithMessage("Status is required");

        When(x => x.Status is not null, () =>
        {
            RuleFor(x => x.Status.Key)
                .Equal(x => x.Key)
                .WithMessage("The status must be for the module in the route");
        });
    }
}
