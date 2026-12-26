using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Platform;
using System.Globalization;

namespace Meezan.UnitTests.Application;

/// <summary>The funds are read at 1:00 at night in Cairo, which is 23:00 UTC in winter and 22:00 UTC in summer.</summary>
public sealed class JobCatalogTests
{
    [Fact]
    public void Funds_have_three_jobs_every_night() =>
        Assert.Equal(
            [("fund-prices", "0 1 * * *"), ("fund-gaps", "15 1 * * *"), ("new-funds", "30 1 * * *")],
            JobCatalog.All.Where(x => x.Name.Contains("fund")).Select(x => (x.Name, x.DefaultSchedule)));

    [Fact]
    public void Accounts_job_is_disabled_by_default() =>
        Assert.False(JobCatalog.Find(SyncNames.Accounts)!.DefaultEnabled);

    [Theory]
    [InlineData("2026-12-25T07:59:50", "2026-12-24T20:00:10", false)]
    [InlineData("2026-12-25T08:00:10", "2026-12-24T20:00:10", true)] // 10:00 in Cairo.
    [InlineData("2026-12-25T10:50:00", "2026-12-24T20:00:10", true)] // Asleep at 10:00, back at 12:50.
    [InlineData("2026-12-25T10:50:00", "2026-12-25T08:00:10", false)]
    [InlineData("2026-12-25T23:30:00", "2026-12-25T17:00:10", false)] // More than three hours after 22:00: morning reads it.
    public void Gold_is_read_five_times_a_day(string now, string lastRun, bool expected) => Assert.Equal(expected, IsDue(now, Utc(lastRun), SyncNames.Gold));

    [Fact]
    public void Every_schedule_can_be_read() => Assert.All(JobCatalog.All, job => Assert.NotNull(CronSchedule.TryParse(job.DefaultSchedule)));

    [Theory]
    [InlineData("2026-12-24T22:59:50", false)]
    [InlineData("2026-12-24T23:00:10", true)]
    [InlineData("2027-07-01T21:59:50", false)]
    [InlineData("2027-07-01T22:00:10", true)]
    [InlineData("2027-04-29T22:00:10", true)] // The clock jumps from 00:00 to 01:00.
    [InlineData("2027-10-28T22:59:50", false)] // The clock went back from 24:00 to 23:00.
    [InlineData("2027-10-28T23:00:10", true)]
    public void Prices_start_at_one_in_cairo_all_year(string now, bool expected) => Assert.Equal(expected, IsDue(now, lastRun: Utc(now).AddHours(-23)));

    [Theory]
    [InlineData("2026-12-25T08:00:00", "2026-12-23T23:00:10", true)] // Off at night, back at 10:00.
    [InlineData("2026-12-25T21:30:00", "2026-12-20T23:00:10", true)] // Off for days: one run, not one for each night.
    [InlineData("2026-12-25T08:01:00", "2026-12-25T08:00:05", false)]
    public void A_missed_night_is_read_once_when_the_machine_is_back(string now, string lastRun, bool expected) => Assert.Equal(expected, IsDue(now, Utc(lastRun)));

    private static bool IsDue(string now, DateTime lastRun, string name = SyncNames.FundPrices)
    {
        var job = JobCatalog.Find(name)!;
        return JobTiming.IsDue(new JobSetting { Name = job.Name, Schedule = job.DefaultSchedule, IsEnabled = true, UpdatedAt = Utc("2026-12-01T00:00:00"), LastRunAt = lastRun }, Utc(now), job.CatchUp);
    }

    private static DateTime Utc(string text) => DateTime.SpecifyKind(DateTime.Parse(text, CultureInfo.InvariantCulture), DateTimeKind.Utc);
}
