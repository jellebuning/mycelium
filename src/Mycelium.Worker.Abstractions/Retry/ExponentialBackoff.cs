namespace Mycelium.Worker.Abstractions.Retry;

public static class ExponentialBackoff
{
    /// <summary>The wait after <paramref name="current"/>: twice as long, but never longer than <paramref name="max"/>.</summary>
    public static TimeSpan Next(TimeSpan current, TimeSpan max) => TimeSpan.FromTicks(Math.Min(current.Ticks * 2, max.Ticks));
}
