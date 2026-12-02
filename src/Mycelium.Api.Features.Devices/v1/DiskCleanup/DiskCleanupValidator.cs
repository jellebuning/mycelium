using FluentValidation;

namespace Mycelium.Api.Features.Devices.v1.DiskCleanup;

public sealed class DiskCleanupValidator : AbstractValidator<DiskCleanupCommand>
{
    public DiskCleanupValidator()
    {
        RuleFor(x => x.MinimumAgeHours)
            .InclusiveBetween(1, 8760)
            .When(x => x.MinimumAgeHours.HasValue)
            .WithMessage("MinimumAgeHours must be between 1 and 8760");

        RuleFor(x => x.JournalRetentionDays)
            .InclusiveBetween(1, 365)
            .When(x => x.JournalRetentionDays.HasValue)
            .WithMessage("JournalRetentionDays must be between 1 and 365");
    }
}
