using Meezan.Domain.Services.Income;

namespace Meezan.UnitTests.Domain;

public sealed class MonthBoundsTests
{
    [Fact]
    public void Real_starts_come_first_and_older_months_step_back_from_the_oldest()
    {
        var starts = MonthBounds.Starts(new(2026, 12, 24), [new(2026, 11, 25), new(2026, 12, 24)], 4);

        Assert.Equal([new(2026, 9, 25), new(2026, 10, 25), new(2026, 11, 25), new(2026, 12, 24)], starts);
    }

    [Fact]
    public void Only_the_latest_months_are_kept()
    {
        var starts = MonthBounds.Starts(new(2026, 12, 1), [new(2026, 10, 1), new(2026, 11, 1), new(2026, 12, 1)], 2);

        Assert.Equal([new(2026, 11, 1), new(2026, 12, 1)], starts);
    }

    [Fact]
    public void Totals_fall_in_their_month_and_empty_first_months_are_left_out()
    {
        DateOnly[] starts = [new(2026, 9, 25), new(2026, 10, 25), new(2026, 11, 25)];

        var totals = MonthBounds.Totals(starts, [(new(2026, 10, 25), 100), (new(2026, 11, 24), 50), (new(2026, 11, 25), 7), (new(2026, 9, 1), 999)]);

        Assert.Equal([150, 7], totals);
    }

    [Fact]
    public void The_running_month_stays_even_when_empty() => Assert.Equal([0], MonthBounds.Totals([new(2026, 11, 25), new(2026, 12, 25)], []));
}
