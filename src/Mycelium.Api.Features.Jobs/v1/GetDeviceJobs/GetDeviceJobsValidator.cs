using FluentValidation;
using Microsoft.AspNetCore.Http;
using Mycelium.Api.Features.Jobs.Common;

namespace Mycelium.Api.Features.Jobs.v1.GetDeviceJobs;

public sealed class GetDeviceJobsValidator : AbstractValidator<GetDeviceJobsQuery>
{
    public GetDeviceJobsValidator(IHttpContextAccessor httpContextAccessor)
    {
        RuleFor(x => x.DeviceId).MustBeTheCallingDevice(httpContextAccessor);
    }
}
