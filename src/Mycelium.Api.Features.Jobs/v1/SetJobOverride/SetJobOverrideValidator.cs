using FluentValidation;
using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Api.Features.Jobs.v1.UpdateJobDefinition;

namespace Mycelium.Api.Features.Jobs.v1.SetJobOverride;

public sealed class SetJobOverrideValidator : AbstractValidator<SetJobOverrideCommand>
{
    public SetJobOverrideValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Key)
            .Must(key => JobCatalog.Find(key) is not null)
            .WithMessage("Unknown job");

        RuleFor(x => x.Request).NotNull().WithMessage("Request is required");

        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request.Cron).MustBeAValidCron()
                .When(x => !string.IsNullOrWhiteSpace(x.Request.Cron));

            RuleFor(x => x.Request.TimeoutSeconds!.Value)
                .InclusiveBetween(1, UpdateJobDefinitionValidator.MaxTimeoutSeconds)
                .When(x => x.Request.TimeoutSeconds is not null)
                .WithMessage($"Timeout must be between 1 and {UpdateJobDefinitionValidator.MaxTimeoutSeconds} seconds");
        });
    }
}
