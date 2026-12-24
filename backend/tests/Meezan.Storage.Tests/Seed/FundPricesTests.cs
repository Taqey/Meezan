using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Seed.Market;

namespace Meezan.Storage.Tests.Seed;

public sealed class FundPricesTests
{
    [Fact]
    public void The_undated_current_price_never_becomes_a_day()
    {
        var history = Enumerable.Range(0, 30).Select(i => new PricePoint(new DateOnly(2026, 10, 6).AddDays(i), 750 + i)).ToList();

        var clean = FundPrices.Clean(history, 790.9m, mixesUnits: false, isSteady: false, _ => { });

        Assert.Equal(history, clean);
    }
}
