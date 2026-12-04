using FluentValidation;
using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Contracts.Dto.Device.Jobs;
using JobKind = Mycelium.Api.Persistence.Entities.JobKind;

namespace Mycelium.Api.Features.Jobs.v1.UpdateJobDefinition;

public sealed class UpdateJobDefinitionValidator : AbstractValidator<UpdateJobDefinitionCommand>
{
    public const int MaxTimeoutSeconds = 86400;

    public UpdateJobDefinitionValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Key)
            .Must(key => JobCatalog.Find(key) is not null)
            .WithMessage("Unknown job");

        RuleFor(x => x.Request).NotNull().WithMessage("Request is required");

        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request.TimeoutSeconds)
                .InclusiveBetween(1, MaxTimeoutSeconds)
                .WithMessage($"Timeout must be between 1 and {MaxTimeoutSeconds} seconds");

            RuleFor(x => x.Request.Cron).MustBeAValidCron()
                .When(x => !string.IsNullOrWhiteSpace(x.Request.Cron));

            RuleFor(x => x.Request.Cron)
                .NotEmpty()
                .When(x => x.Request.Triggers.HasFlag(JobTriggerType.Scheduled))
                .WithMessage("A scheduled job needs a cron expression");

            RuleFor(x => x.Request.Triggers)
                .Must((command, triggers) => !command.Request.Enabled || triggers != JobTriggerType.None)
                .WithMessage("An enabled job needs at least one trigger");

            RuleFor(x => x.Request.Triggers)
                .Must((command, triggers) => JobCatalog.Find(command.Key)?.Kind != JobKind.Collector || !triggers.HasFlag(JobTriggerType.OnCommand))
                .WithMessage("A collector cannot be run on command");
        });
    }
}
