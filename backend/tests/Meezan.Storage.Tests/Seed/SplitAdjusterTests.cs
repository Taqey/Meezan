using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Admin.Sync.Helpers;
using Meezan.Seed.Market;

namespace Meezan.Storage.Tests.Seed;

public sealed class SplitAdjusterTests
{
    private static readonly DateOnly Start = new(2026, 3, 1);

    [Fact]
    public void A_split_scales_the_earlier_prices_and_leaves_the_last_one()
    {
        var (points, adjustments) = SplitAdjuster.Adjust(Daily(38, 39, 40, 39, 40, 40, 10, 10.2m, 10.1m, 10.3m, 10.4m, 10.5m));

        Assert.Equal([9.5m, 9.75m, 10, 9.75m, 10, 10, 10, 10.2m, 10.1m, 10.3m, 10.4m, 10.5m], points.Select(x => x.Price));
        Assert.Equal(new SplitAdjustment(Start.AddDays(6), 40, 10, 0.25m), Assert.Single(adjustments));
    }

    [Fact]
    public void A_bonus_issue_of_one_for_two_is_adjusted() =>
        Assert.Equal(0.666667m, Assert.Single(SplitAdjuster.Adjust(Daily(30, 30, 30, 30, 30, 30, 20, 20, 20, 20, 20, 20)).Adjustments).Ratio);

    [Fact]
    public void Two_actions_multiply()
    {
        var (points, adjustments) = SplitAdjuster.Adjust(Daily(80, 80, 80, 80, 80, 80, 40, 40, 40, 40, 40, 40, 40, 10, 10));

        Assert.Equal(2, adjustments.Count);
        Assert.All(points, point => Assert.Equal(10, point.Price));
    }

    [Fact]
    public void A_step_that_comes_back_is_left_to_the_spike_rule()
    {
        var spike = Daily(20, 20, 20, 20, 20, 20, 14, 14.2m, 19.8m, 20, 20, 20);

        Assert.Empty(SplitAdjuster.Adjust(spike).Adjustments);
        Assert.Equal(10, PriceCleaner.DropSpikes(spike, SplitAdjuster.SmallestAction, _ => { }).Count);
    }

    [Fact]
    public void A_rise_past_the_limit_is_a_real_move()
    {
        var prices = Daily(10, 10, 10, 10, 10, 10, 13, 13, 13, 13, 13, 13);
        var result = SplitAdjuster.Adjust(prices);
        Assert.Empty(result.Adjustments);
        Assert.Equal(prices, result.Points);
    }

    [Fact]
    public void A_step_over_a_long_gap_is_untouched()
    {
        List<PricePoint> points = [.. Daily(20, 20, 20, 20, 20, 20), .. Daily(8, 8, 8).Select(x => x with { Day = x.Day.AddDays(13) })];

        var result = SplitAdjuster.Adjust(points);

        Assert.Empty(result.Adjustments);
        Assert.Equal(points, result.Points);
    }

    [Fact]
    public void The_first_five_trading_days_and_normal_moves_are_untouched()
    {
        Assert.Empty(SplitAdjuster.Adjust(Daily(10, 14, 14, 20, 20, 20, 20)).Adjustments);
        Assert.Empty(SplitAdjuster.Adjust(Daily(10, 10, 10, 10, 10, 10, 12, 14.4m, 11.52m)).Adjustments);
    }

    private static List<PricePoint> Daily(params decimal[] prices) => [.. prices.Select((price, i) => new PricePoint(Start.AddDays(i), price))];
}
