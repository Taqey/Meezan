using Meezan.Application.Common.Models;
using Meezan.Seed;
using Meezan.Seed.Market;

namespace Meezan.IntegrationTests.Seed;

/// <summary>The unit prices of November and December 2026 that were read once from another source.</summary>
public sealed class FundPriceGapTests
{
    private static readonly FundPriceGap Gap = FundPriceGap.Read(SeedOptions.Parse([]).Repository);
    private static readonly PricePoint Wrong = new(new(2026, 10, 25), 96.67m), Before = new(new(2026, 11, 3), 87.63m), After = new(new(2026, 12, 23), 87.5m);

    [Fact]
    public void The_hole_is_filled_and_a_stored_price_stays()
    {
        PricePoint own = new(new(2026, 11, 15), 1m);

        var filled = Gap.Fill("K70", [Before, own, After]);

        Assert.Contains(own, filled);
        Assert.Equal([Before, After], filled.Where(x => x.Day == Before.Day || x.Day == After.Day));
        Assert.All(filled.Zip(filled.Skip(1)), x => Assert.InRange(x.Second.Day.DayNumber - x.First.Day.DayNumber, 1, 7));
    }

    [Fact]
    public void A_wrong_day_is_corrected_only_while_it_is_wrong()
    {
        Assert.Equal(80.93m, Gap.Fill("K70", [Wrong, Before, After])[0].Price);
        Assert.Equal(81m, Gap.Fill("K70", [Wrong with { Price = 81m }, Before, After])[0].Price);
    }

    [Fact]
    public void Doing_it_again_or_for_another_fund_changes_nothing()
    {
        var once = Gap.Fill("K70", [Wrong, Before, After]);

        Assert.Empty(Gap.Missing("K70", once));
        Assert.Empty(Gap.Missing("NONE", [Before]));
    }
}
