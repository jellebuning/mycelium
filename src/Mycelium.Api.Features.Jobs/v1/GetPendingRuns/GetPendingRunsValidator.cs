using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Jobs.Common;

namespace Mycelium.Api.Features.Jobs.v1.GetPendingRuns;

public sealed class GetPendingRunsValidator : AbstractValidator<GetPendingRunsQuery>
{
    public GetPendingRunsValidator(IHttpContextAccessor httpContextAccessor) =>
        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);
}
