using Meezan.Application.Common.Models;
using Meezan.Seed.Market;

namespace Meezan.IntegrationTests.Seed;

public sealed class FundPricesTests
{
    [Fact]
    public void The_undated_current_price_never_becomes_a_day()
    {
        var history = Enumerable.Range(0, 30).Select(i => new PricePoint(new DateOnly(2026, 10, 6).AddDays(i), 750 + i)).ToList();

        var clean = FundPrices.Clean(history, 790.9m, mixesUnits: false, isSteady: false, _ => { });

        Assert.Equal(history, clean);
    }

    [Fact]
    public void Days_read_after_the_download_stay()
    {
        PricePoint[] downloaded = [new(new(2026, 11, 4), 10), new(new(2026, 11, 5), 11)];
        PricePoint[] stored = [new(new(2026, 11, 4), 9), new(new(2026, 12, 24), 12)];

        Assert.Equal([.. downloaded, stored[1]], FundPrices.WithNewer(downloaded, stored));
    }
}
