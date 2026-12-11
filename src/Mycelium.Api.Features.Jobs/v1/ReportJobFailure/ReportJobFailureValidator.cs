using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Jobs.Catalog;
using Mycelium.Api.Features.Jobs.Common;
using Mycelium.Contracts.Dto.Device.Jobs;

namespace Mycelium.Api.Features.Jobs.v1.ReportJobFailure;

public sealed class ReportJobFailureValidator : AbstractValidator<ReportJobFailureCommand>
{
    public ReportJobFailureValidator(IHttpContextAccessor httpContextAccessor)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);

        RuleFor(x => x.Key)
            .Must(key => JobCatalog.Find(key) is { Kind: Persistence.Entities.JobKind.Job })
            .WithMessage("Unknown job");

        RuleFor(x => x.Envelope).NotNull().WithMessage("Run is required");

        When(x => x.Envelope is not null, () =>
        {
            RuleFor(x => x.Envelope.Status)
                .Must(status => status is JobRunStatus.Failed or JobRunStatus.TimedOut)
                .WithMessage("Only failed or timed out runs are reported here; a successful run sends its typed result");

            RuleFor(x => x.Envelope.CompletedAt)
                .GreaterThanOrEqualTo(x => x.Envelope.StartedAt)
                .WithMessage("CompletedAt must not be before StartedAt");
        });
    }
}
