using Meezan.Domain.Services.Expenses;

namespace Meezan.UnitTests.Domain;

public sealed class SpendingStatsTests
{
    private static readonly DateOnly[] Months = [new(2026, 9, 1), new(2026, 10, 1), new(2026, 11, 1), new(2026, 12, 1)];

    [Fact]
    public void The_average_leaves_out_the_running_month_and_empty_ones()
    {
        var stats = SpendingStats.Build(Months, [(new(2026, 10, 5), 300), (new(2026, 11, 5), 100), (new(2026, 12, 5), 900)], new(2026, 12, 10));

        Assert.Equal(200, stats.Average);
        Assert.Equal([(new DateOnly(2026, 10, 1), 300m), (new DateOnly(2026, 11, 1), 100m), (new DateOnly(2026, 12, 1), 900m)], stats.Periods);
    }

    [Fact]
    public void The_running_month_is_compared_with_the_same_days_of_the_one_before()
    {
        var stats = SpendingStats.Build(Months, [(new(2026, 11, 10), 100), (new(2026, 11, 11), 5000)], new(2026, 12, 10));

        Assert.Equal(100, stats.CompareWith);
    }

    [Fact]
    public void Nothing_to_compare_with_is_not_zero()
    {
        var stats = SpendingStats.Build(Months, [(new(2026, 12, 10), 100)], new(2026, 12, 10));

        Assert.Null(stats.CompareWith);
        Assert.Equal(0, stats.Average);
        Assert.Single(stats.Periods);
    }

    [Theory]
    [InlineData("2026-12-24", "2026-12-19")]
    [InlineData("2026-12-19", "2026-12-19")]
    [InlineData("2026-12-18", "2026-12-12")]
    public void Weeks_start_on_saturday(string today, string start) =>
        Assert.Equal(DateOnly.Parse(start), SpendingStats.WeekStarts(DateOnly.Parse(today), 8)[^1]);

    [Fact]
    public void Weeks_and_years_go_back_evenly()
    {
        Assert.Equal(new(2026, 10, 31), SpendingStats.WeekStarts(new(2026, 12, 24), 8)[0]);
        Assert.Equal([new(2025, 1, 1), new(2026, 1, 1)], SpendingStats.YearStarts(new(2026, 12, 24), 2));
    }
}
