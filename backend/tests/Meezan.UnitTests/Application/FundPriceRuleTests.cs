using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Funds;

namespace Meezan.UnitTests.Application;

/// <summary>Our last price is 20 on 5 November.</summary>
public sealed class FundPriceRuleTests
{
    private static readonly DateOnly Today = new(2026, 12, 24);

    [Theory]
    [InlineData(21.5, "2026-12-23", "equity", 21.5)]
    [InlineData(2150, "2026-12-23", "equity", 21.5)] // In piasters.
    [InlineData(20.8, "2026-12-23", "money_market", 20.8)]
    [InlineData(21, "2026-11-05", "equity", 21)] // The source corrected the same day.
    public async Task Stores_the_price_on_its_day(double price, string day, string kind, double stored)
    {
        var (point, skipped) = await RunAsync((decimal)price, day, kind);

        Assert.Equal(new PricePoint(DateOnly.Parse(day), (decimal)stored), point);
        Assert.Empty(skipped);
    }

    [Theory]
    [InlineData(null, "2026-12-23", "equity", "no price")]
    [InlineData(21.0, null, "equity", "no price")]
    [InlineData(21.0, "2026-12-25", "equity", "has not come")]
    [InlineData(21.0, "2026-10-28", "equity", "older than ours")]
    [InlineData(28.0, "2026-12-23", "equity", "REVIEW")]
    [InlineData(23.0, "2026-12-23", "money_market", "REVIEW")]
    public async Task Says_why_a_price_is_not_stored(double? price, string? day, string kind, string reason)
    {
        var (point, skipped) = await RunAsync((decimal?)price, day, kind);

        Assert.Null(point);
        Assert.Contains(reason, Assert.Single(skipped));
    }

    [Fact]
    public async Task The_same_price_on_the_same_day_is_not_news()
    {
        var (point, skipped) = await RunAsync(20, "2026-11-05", "equity");

        Assert.Null(point);
        Assert.Empty(skipped);
    }

    private static async Task<(PricePoint? Point, List<string> Skipped)> RunAsync(decimal? price, string? day, string kind)
    {
        var fund = new Fund { Code = "X", OfficialNameAr = "x", Performance = new FundPerformance { Price = 20, PriceOn = new(2026, 11, 5) } };
        var from = new SourceFund(1, "X", "x", null, kind, "EGP", null, true, null, null, null, null, null, null, null, null, null, price, day is null ? null : DateOnly.Parse(day), "x", null);
        var skipped = new List<string>();
        return (await FundUpdate.NewDayAsync(fund, from, Today, new OneDay(), _ => { }, skipped.Add, CancellationToken.None), skipped);
    }

    private sealed class OneDay : IPriceGaps
    {
        public Task<PriceGapsResult> CompareAsync(string fundCode, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default) =>
            Task.FromResult(points[0].Day != new DateOnly(2026, 11, 5) ? new PriceGapsResult(points, []) : new([], points[0].Price == 20 ? [] : points));
    }
}
