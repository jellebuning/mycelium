using FluentValidation;

namespace Mycelium.Api.Features.Devices.v1.ReportDiskCleanupResult;

public sealed class ReportDiskCleanupResultValidator : AbstractValidator<ReportDiskCleanupResultCommand>
{
    public ReportDiskCleanupResultValidator()
    {
        RuleFor(x => x.Report).NotNull().WithMessage("Report is required");

        When(x => x.Report is not null, () =>
        {
            RuleFor(x => x.Report.CompletedAt)
                .GreaterThanOrEqualTo(x => x.Report.StartedAt)
                .WithMessage("CompletedAt must not be before StartedAt");

            RuleFor(x => x.Report.Targets)
                .Must(targets => targets.All(t => t.BytesFreed >= 0 && t.FilesDeleted >= 0 && t.FilesSkipped >= 0))
                .WithMessage("Target counts must not be negative");
        });
    }
}
