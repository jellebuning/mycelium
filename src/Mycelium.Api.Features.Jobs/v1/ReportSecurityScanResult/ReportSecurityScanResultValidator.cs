using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Jobs.Common;

namespace Mycelium.Api.Features.Jobs.v1.ReportSecurityScanResult;

public sealed class ReportSecurityScanResultValidator : AbstractValidator<ReportSecurityScanResultCommand>
{
    public ReportSecurityScanResultValidator(IHttpContextAccessor httpContextAccessor)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);

        RuleFor(x => x.Report).NotNull().WithMessage("Report is required");

        When(x => x.Report is not null, () =>
        {
            RuleFor(x => x.Report.Result).NotNull().WithMessage("Result is required");

            RuleFor(x => x.Report.CompletedAt)
                .GreaterThanOrEqualTo(x => x.Report.StartedAt)
                .WithMessage("CompletedAt must not be before StartedAt");
        });
    }
}
