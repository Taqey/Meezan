using Meezan.Infrastructure.Services.BackgroundServices;
using Meezan.Infrastructure.Services.Scraping.Clients;

namespace Meezan.Infrastructure.Tests.BackgroundServices;

public class BackgroundServicesScheduleTests
{
    [Fact]
    public void TradingViewScraperClient_Parses_Scanner_Json_Correctly()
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

        var quotes = TradingViewScraperClient.ParseScannerResponse(json);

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

        var pivot = TradingViewScraperClient.ComputeNextSessionPivot(quotes[0].High, quotes[0].Low, quotes[0].Close);
        Assert.NotNull(pivot);
        Assert.Equal(125.50m, pivot.Value.Pivot);
        Assert.Equal(127.00m, pivot.Value.R1);
        Assert.Equal(124.00m, pivot.Value.S1);
        Assert.Equal(128.50m, pivot.Value.R2);
        Assert.Equal(122.50m, pivot.Value.S2);
    }

    [Fact]
    public void SwitchableStockScraperClient_Normalizes_Provider_Names()
    {
        Assert.Equal("TradingView", SwitchableStockScraperClient.NormalizeProvider(null));
        Assert.Equal("TradingView", SwitchableStockScraperClient.NormalizeProvider("tradingview"));
        Assert.Equal("Mubasher", SwitchableStockScraperClient.NormalizeProvider(" Mubasher "));
        Assert.Equal("Starta", SwitchableStockScraperClient.NormalizeProvider("STARTA"));
        Assert.Equal("Auto", SwitchableStockScraperClient.NormalizeProvider("auto"));
        Assert.Equal("TradingView", SwitchableStockScraperClient.NormalizeProvider("unknown"));
    }

    [Fact]
    public void CairoTimeHelper_Resolves_NonNull_TimeZone()
    {
        var tz = CairoTimeHelper.Resolve();
        Assert.NotNull(tz);
        Assert.True(tz.BaseUtcOffset >= TimeSpan.FromHours(2));
    }

    [Fact]
    public void MarketSnapshotsBackgroundService_Skips_Friday_And_Saturday()
    {
        // Thursday 2026-12-10 at 15:00 UTC (17:00 Cairo, after 16:00 run) -> should skip Fri & Sat -> Sunday 16:00 Cairo
        var thursdayEveningUtc = new DateTime(2026, 12, 10, 15, 0, 0, DateTimeKind.Utc);
        var delay = MarketSnapshotsBackgroundService.ComputeDelayUntilNextRun(thursdayEveningUtc);
        var nextUtc = thursdayEveningUtc + delay;
        var nextCairo = CairoTimeHelper.NowCairo(nextUtc);

        Assert.Equal(DayOfWeek.Sunday, nextCairo.DayOfWeek);
        Assert.Equal(16, nextCairo.Hour);
        Assert.Equal(0, nextCairo.Minute);
    }

    [Fact]
    public void MarketSnapshotsBackgroundService_Schedules_SameDay_When_Before_16_Cairo()
    {
        // Sunday 2026-12-06 at 10:00 UTC (12:00 Cairo) -> same day 16:00 Cairo
        var sundayMorningUtc = new DateTime(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);
        var delay = MarketSnapshotsBackgroundService.ComputeDelayUntilNextRun(sundayMorningUtc);
        var nextCairo = CairoTimeHelper.NowCairo(sundayMorningUtc + delay);

        Assert.Equal(DayOfWeek.Sunday, nextCairo.DayOfWeek);
        Assert.Equal(new DateOnly(2026, 12, 6), DateOnly.FromDateTime(nextCairo));
        Assert.Equal(16, nextCairo.Hour);
    }
}
