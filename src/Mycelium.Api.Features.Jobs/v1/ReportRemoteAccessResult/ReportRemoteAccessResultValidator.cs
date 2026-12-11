using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Jobs.Common;

namespace Mycelium.Api.Features.Jobs.v1.ReportRemoteAccessResult;

public sealed class ReportRemoteAccessResultValidator : AbstractValidator<ReportRemoteAccessResultCommand>
{
    public ReportRemoteAccessResultValidator(IHttpContextAccessor httpContextAccessor)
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
                RuleFor(x => x.Report.Result.ConnectionId).NotEmpty().MaximumLength(200);
            });
        });
    }
}
