using Meezan.Application.Features.Indices.Common.Helpers;

namespace Meezan.UnitTests.Application;

public sealed class IndexFreshnessTests
{
    private static readonly DateTime Now = new(2026, 12, 24, 14, 10, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = new(2026, 12, 24);

    [Fact]
    public void An_index_left_behind_has_no_change_and_a_real_zero_stays()
    {
        Assert.Null(IndexFreshness.ChangeOf(0, new DateTime(2026, 9, 26, 15, 56, 0), Now, Today));
        Assert.Null(IndexFreshness.ChangeOf(0, Now.AddDays(-1), Now, Today));
        Assert.Null(IndexFreshness.ChangeOf(0.5m, null, Now, Today));
        Assert.Equal(0, IndexFreshness.ChangeOf(0, Now.AddMinutes(-20), Now, Today));
    }

    [Fact]
    public void When_no_index_was_refreshed_for_long_none_has_a_change()
    {
        var old = Now.AddDays(-11);
        Assert.Null(IndexFreshness.ChangeOf(0.4m, old, old, Today));
        Assert.Equal(0.4m, IndexFreshness.ChangeOf(0.4m, Now.AddDays(-4), Now.AddDays(-4), Today));
    }

    [Fact]
    public void The_same_value_on_a_later_day_keeps_its_old_time()
    {
        var stored = Now.AddDays(-1);
        Assert.Equal(stored, IndexFreshness.TimeOf(6035.18m, null, 6035.18m, stored, Now));
        Assert.Equal(Now, IndexFreshness.TimeOf(6035.19m, null, 6035.18m, stored, Now));
        Assert.Equal(Now.AddHours(-1), IndexFreshness.TimeOf(6035.18m, Now.AddHours(-1), 6035.18m, stored, Now));
    }
}
