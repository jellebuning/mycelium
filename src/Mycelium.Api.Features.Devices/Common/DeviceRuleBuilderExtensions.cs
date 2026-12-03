using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Mycelium.Contracts.Results;

namespace Mycelium.Api.Features.Devices.Common;

public static class DeviceRuleBuilderExtensions
{
    public static IRuleBuilderOptionsConditions<T, int> MustBeTheCallingDevice<T>(this IRuleBuilder<T, int> ruleBuilder, IHttpContextAccessor httpContextAccessor) =>
        ruleBuilder.Custom((deviceId, context) =>
        {
            var user = httpContextAccessor.HttpContext?.User;
            if (user is null)
            {
                Fail(context, Error.Unauthorized("Auth.Unauthorized", "Unauthorized"));
                return;
            }

            var claim = user.Claims.FirstOrDefault(c => c.Type == "Id")?.Value;
            if (!int.TryParse(claim, out var tokenDeviceId) || tokenDeviceId != deviceId)
            {
                Fail(context, Error.Forbidden("Device.AccessDenied", "No access to other devices"));
            }
        });

    private static void Fail<T>(ValidationContext<T> context, Error error) =>
        context.AddFailure(new ValidationFailure(context.PropertyPath, error.Description) { CustomState = error });
}
