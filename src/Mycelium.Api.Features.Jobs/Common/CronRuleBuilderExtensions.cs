using Cronos;
using FluentValidation;

namespace Mycelium.Api.Features.Jobs.Common;

public static class CronRuleBuilderExtensions
{
    /// <summary>A standard five-field cron expression (the same format the worker evaluates).</summary>
    public static IRuleBuilderOptions<T, string?> MustBeAValidCron<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
        ruleBuilder
            .Must(cron => cron is not null && CronExpression.TryParse(cron, CronFormat.Standard, out _))
            .WithMessage("Cron must be a valid five-field cron expression");
}
