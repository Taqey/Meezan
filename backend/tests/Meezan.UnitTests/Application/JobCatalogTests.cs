using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Platform;
using System.Globalization;

namespace Meezan.UnitTests.Application;

/// <summary>The funds are read at 1:00 at night in Cairo, which is 23:00 UTC in winter and 22:00 UTC in summer.</summary>
public sealed class JobCatalogTests
{
    [Theory]
    [InlineData(SyncNames.FundPrices, "0 1 * * *")]
    [InlineData(SyncNames.NewFunds, "30 1 * * *")]
    [InlineData(SyncNames.FundDetails, "45 1 * * 5")]
    [InlineData(SyncNames.FundHistory, "45 1 * * 6")]
    public void Fund_jobs_run_at_night(string name, string schedule) => Assert.Equal(schedule, JobCatalog.Find(name)!.DefaultSchedule);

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

    private static bool IsDue(string now, DateTime lastRun)
    {
        var job = JobCatalog.Find(SyncNames.FundPrices)!;
        return JobTiming.IsDue(new JobSetting { Name = job.Name, Schedule = job.DefaultSchedule, IsEnabled = true, UpdatedAt = Utc("2026-12-01T00:00:00"), LastRunAt = lastRun }, Utc(now), job.CatchUp);
    }

    private static DateTime Utc(string text) => DateTime.SpecifyKind(DateTime.Parse(text, CultureInfo.InvariantCulture), DateTimeKind.Utc);
}
