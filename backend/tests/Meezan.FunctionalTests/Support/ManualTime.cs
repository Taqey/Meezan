namespace Meezan.FunctionalTests.Support;

/// <summary>A clock the test moves. It starts on 24 December 2026, noon in Cairo.</summary>
public sealed class ManualTime : TimeProvider
{
    public static readonly DateOnly StartDay = new(2026, 12, 24);
    private static readonly DateTimeOffset Start = new(2026, 12, 24, 10, 0, 0, TimeSpan.Zero);
    private long _ticks = Start.Ticks;

    public override DateTimeOffset GetUtcNow() => new(Interlocked.Add(ref _ticks, TimeSpan.TicksPerMillisecond), TimeSpan.Zero);

    public void Reset() => Interlocked.Exchange(ref _ticks, Start.Ticks);

    public void GoTo(DateOnly day) => Interlocked.Exchange(ref _ticks, day.ToDateTime(new TimeOnly(10, 0)).Ticks);

    public void Advance(TimeSpan time) => Interlocked.Add(ref _ticks, time.Ticks);
}
