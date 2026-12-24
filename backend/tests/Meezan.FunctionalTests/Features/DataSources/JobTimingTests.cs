using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Platform;

namespace Meezan.FunctionalTests.Features.DataSources;

/// <summary>In December Cairo is two hours ahead of UTC, so 16:00 there is 14:00 here.</summary>
public sealed class JobTimingTests
{
    private const string AfterClose = "0 16 * * 0-4";
    private static readonly TimeSpan SixHours = TimeSpan.FromHours(6);

    [Theory]
    [InlineData("2026-12-24T13:59:59", null, false)]
    [InlineData("2026-12-24T14:00:10", null, true)]
    [InlineData("2026-12-24T17:30:00", null, true)]
    [InlineData("2026-12-24T17:30:00", "2026-12-24T14:00:10", false)]
    [InlineData("2026-12-24T17:30:00", "2026-12-23T14:00:10", true)]
    [InlineData("2026-12-24T21:00:00", null, false)]
    [InlineData("2026-12-25T14:00:10", "2026-12-24T14:00:10", false)]
    [InlineData("2027-07-01T13:00:10", null, true)]
    [InlineData("2027-07-01T12:59:10", null, false)]
    public void Runs_once_after_its_cairo_time_and_catches_up_for_six_hours(string now, string? lastRun, bool expected) =>
        Assert.Equal(expected, JobTiming.IsDue(Job(lastRun), Utc(now), SixHours));

    [Fact]
    public void A_job_that_is_off_or_was_just_turned_on_waits()
    {
        var off = Job(null);
        off.IsEnabled = false;
        Assert.False(JobTiming.IsDue(off, Utc("2026-12-24T14:00:10"), SixHours));

        var justOn = Job(null);
        justOn.UpdatedAt = Utc("2026-12-24T15:00:00");
        Assert.False(JobTiming.IsDue(justOn, Utc("2026-12-24T15:00:30"), SixHours));
    }

    [Theory]
    [InlineData("0 16 * * 0-4", true)]
    [InlineData("*/15 10-14 * * 0-4", true)]
    [InlineData("0 9 1 1,4,7,10 *", true)]
    [InlineData("0 16 * *", false)]
    [InlineData("60 16 * * *", false)]
    [InlineData("0 16 * * 7", false)]
    [InlineData("*/0 * * * *", false)]
    [InlineData("a b c d e", false)]
    [InlineData(null, false)]
    public void Reads_only_real_schedules(string? text, bool isValid) => Assert.Equal(isValid, CronSchedule.TryParse(text) is not null);

    private static JobSetting Job(string? lastRun) => new() { Name = "quotes", Schedule = AfterClose, IsEnabled = true, UpdatedAt = Utc("2026-12-01T00:00:00"), LastRunAt = lastRun is null ? null : Utc(lastRun) };

    private static DateTime Utc(string text) => DateTime.SpecifyKind(DateTime.Parse(text, System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc);
}
