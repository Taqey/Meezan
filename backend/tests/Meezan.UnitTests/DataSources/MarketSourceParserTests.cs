using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;

namespace Meezan.UnitTests.DataSources;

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
        Assert.Null(quotes[1].Dividends);
    }

    /// <summary>EFIH and COMI on 2026-12-24.</summary>
    [Fact]
    public void Dividends_are_read_with_their_days()
    {
        const string json = """
        { "totalCount": 3, "data": [
          { "s": "EGX:EFIH", "d": ["EFIH", 24.04, 0, 1, "EGP", 1, 1, 24, 25, 23, 0.119011998, 1782388740, 1782734340, 0.113651998, 1798459140, 1798631940] },
          { "s": "EGX:COMI", "d": ["COMI", 127.75, 0, 1, "EGP", 1, 1, 24, 25, 23, 6, 1775563140, 1775735940, null, null, null] },
          { "s": "EGX:FWRY", "d": ["FWRY", 20, 0, 1, "EGP", 1, 1, 24, 25, 23, null, null, null, null, null, null] } ] }
        """;

        var rows = MarketScanParser.ParseScannerResponse(json);

        Assert.Equal([new(0.119011998m, new(2026, 6, 25), new(2026, 6, 29)), new SourceDividend(0.113651998m, new(2026, 12, 28), new(2026, 12, 30))], rows[0].Dividends);
        Assert.Equal([new SourceDividend(6, new(2026, 4, 7), new(2026, 4, 9))], rows[1].Dividends);
        Assert.Empty(rows[2].Dividends!);
    }

    [Fact]
    public void A_dividend_that_looks_wrong_is_left_out_and_named()
    {
        var notes = new List<string>();
        var day = new DateOnly(2026, 5, 18);

        var kept = DividendRules.ToEvents("AAA", "EGP", 12, [new(6.34m, day, null), new(1.449999988m, day, day.AddDays(-1))], notes.Add).ToList();

        Assert.Equal([new StockEvent("AAA", StockEventKind.Dividend, day, 1.45m)], kept);
        Assert.Contains("too much", Assert.Single(notes));
        Assert.Empty(DividendRules.ToEvents("EGSA", "USD", 8.95m, [new(35.42m, day, null)], notes.Add));
        Assert.Contains("USD", notes[^1]);
    }
}
