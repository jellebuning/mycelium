using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Devices.Common;

namespace Mycelium.Api.Features.Devices.v1.Disks.ReportDiskCleanupResult;

public sealed class ReportDiskCleanupResultValidator : AbstractValidator<ReportDiskCleanupResultCommand>
{
    public ReportDiskCleanupResultValidator(IHttpContextAccessor httpContextAccessor)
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

            When(x => x.Report.Result is not null, () =>
            {
                RuleFor(x => x.Report.Result.Targets)
                    .Cascade(CascadeMode.Stop)
                    .NotNull()
                    .Must(targets => targets.All(t => t is not null && !string.IsNullOrWhiteSpace(t.Target) && t.Errors is not null && t is { BytesFreed: >= 0, FilesDeleted: >= 0, FilesSkipped: >= 0 }))
                    .WithMessage("Targets must have a name, include errors and have non-negative counts");
            });
        });
    }
}
