using System.Globalization;
using System.Text.Json;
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

    [Fact]
    public void All_gap_funds_have_valid_ordered_positive_prices_and_include_starta_backfill()
    {
        Assert.Equal(168, Gap.Codes.Count);
        Assert.Contains("K70", Gap.Codes);
        Assert.Contains("AAF", Gap.Codes);
        Assert.Contains("ABM", Gap.Codes);

        foreach (var code in Gap.Codes)
        {
            var points = Gap.Missing(code, []);
            Assert.NotEmpty(points);
            Assert.All(points, p => Assert.True(p.Price > 0m, $"{code} on {p.Day} has non-positive price {p.Price}"));
            Assert.All(points.Zip(points.Skip(1)), pair => Assert.True(pair.Second.Day > pair.First.Day, $"{code} has unordered or duplicate date {pair.Second.Day}"));
        }
    }

    [Fact]
    public void Backfilled_added_funds_have_over_one_year_of_strictly_ascending_positive_prices()
    {
        string[] expectedCodes = ["ABM", "EAL", "GIG", "MIA", "PAM", "RAB"];
        var path = Path.Combine(SeedOptions.Parse([]).Repository, "backend", "data", "seed", "added-funds.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var funds = document.RootElement.GetProperty("funds").EnumerateArray()
            .ToDictionary(x => x.GetProperty("code").GetString()!, StringComparer.Ordinal);

        foreach (var code in expectedCodes)
        {
            Assert.True(funds.TryGetValue(code, out var fund), $"Missing fund {code} in added-funds.json");

            var points = fund.GetProperty("priceHistory").EnumerateArray()
                .Select(p => new PricePoint(
                    DateOnly.ParseExact(p.GetProperty("date").GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    p.GetProperty("price").GetDecimal()))
                .ToList();

            Assert.True(points.Count > 365, $"{code} expected > 365 price points, found {points.Count}");
            Assert.True(points[^1].Day.DayNumber - points[0].Day.DayNumber > 365, $"{code} expected > 365 days span");
            Assert.All(points, p => Assert.True(p.Price > 0m, $"{code} on {p.Day} has non-positive price {p.Price}"));
            Assert.All(points.Zip(points.Skip(1)), pair => Assert.True(pair.Second.Day > pair.First.Day, $"{code} has unordered or duplicate date {pair.Second.Day}"));
        }
    }
}
