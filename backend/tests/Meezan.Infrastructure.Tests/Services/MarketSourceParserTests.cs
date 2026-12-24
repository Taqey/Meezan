using Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

namespace Meezan.Infrastructure.Tests.Services;

/// <summary>The parsers of the market sources, on recorded answers.</summary>
public sealed class MarketSourceParserTests
{
    [Fact]
    public void The_scan_of_every_share_is_read()
    {
        const string json = """
        {
          "totalCount": 2,
          "data": [
            { "s": "EGX:COMI", "d": ["COMI", 125.5, -0.4, 429047441895, "EGP", 7.8, 2.1, 126.0, 127.0, 124.0] },
            { "s": "EGX:TMGH", "d": ["TMGH", 87.3, 1.25, 180307208252, "EGP", null, null] }
          ]
        }
        """;

        var quotes = MarketScanParser.ParseScannerResponse(json);

        Assert.Equal(2, quotes.Count);
        Assert.Equal("COMI", quotes[0].Ticker);
        Assert.Equal(125.5m, quotes[0].Close);
        Assert.Equal(-0.4m, quotes[0].ChangePct);
        Assert.Equal(429047441895m, quotes[0].MarketCap);
        Assert.Equal(7.8m, quotes[0].PeRatio);
        Assert.Equal(2.1m, quotes[0].PbRatio);
        Assert.Equal(126.0m, quotes[0].Open);
        Assert.Equal(127.0m, quotes[0].High);
        Assert.Equal(124.0m, quotes[0].Low);
        Assert.Equal("TMGH", quotes[1].Ticker);
        Assert.Null(quotes[1].PeRatio);
        Assert.Null(quotes[1].High);
    }
}
