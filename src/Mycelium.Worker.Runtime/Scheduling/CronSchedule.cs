using Cronos;

namespace Mycelium.Worker.Runtime.Scheduling;

/// <summary>A standard five-field cron expression evaluated in the device's local time zone.</summary>
internal sealed class CronSchedule
{
    private readonly CronExpression _expression;

    private CronSchedule(CronExpression expression) => _expression = expression;

    public static bool TryParse(string? cron, out CronSchedule? schedule)
    {
        schedule = null;
        if (string.IsNullOrWhiteSpace(cron) || !CronExpression.TryParse(cron, CronFormat.Standard, out var expression))
        {
            return false;
        }

        schedule = new CronSchedule(expression);
        return true;
    }

    /// <summary>The time to wait until the next occurrence, or null when the expression never fires again.</summary>
    public TimeSpan? NextDelay(TimeProvider timeProvider)
    {
        var now = timeProvider.GetUtcNow();
        var next = _expression.GetNextOccurrence(now, timeProvider.LocalTimeZone);
        return next is null ? null : next.Value - now;
    }
}
