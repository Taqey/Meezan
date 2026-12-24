using Meezan.Domain.Services.Stocks;
using System.Text.Json;

namespace Meezan.UnitTests.Domain;

/// <summary><c>weekly-returns.json</c> holds three years of real closes and the figures a separate Python script got from them with its own least squares.</summary>
public sealed class StockStatisticsTests
{
    private static readonly DateOnly Sunday = new(2024, 1, 7);
    private static readonly JsonElement Recorded = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Cases", "weekly-returns.json"))).RootElement;
    private static readonly List<(DateOnly Day, double Price)> Index = Closes(Recorded.GetProperty("index"));

    public static TheoryData<string> Shares => [.. Recorded.GetProperty("shares").EnumerateArray().Select(x => x.GetProperty("ticker").GetString()!)];

    [Theory]
    [MemberData(nameof(Shares))]
    public void Matches_an_independent_regression(string ticker)
    {
        var expected = Recorded.GetProperty("shares").EnumerateArray().Single(x => x.GetProperty("ticker").GetString() == ticker);

        var measure = StockStatistics.Measure(ticker, 10, Closes(expected.GetProperty("closes")), Index.ToDictionary(x => x.Day, x => x.Price));

        if (expected.GetProperty("refusal").GetString() is { } reason)
        {
            Assert.Equal(Enum.Parse<StockRefusal>(reason, ignoreCase: true), measure.Refusal);
            return;
        }

        var fit = measure.Fit!;
        Assert.Equal(expected.GetProperty("weeks").GetInt32(), fit.Weeks.Count);
        foreach (var (name, value) in new[] { ("alpha", fit.Alpha), ("alphaError", fit.AlphaError), ("beta", fit.Beta), ("residualVariance", fit.ResidualVariance), ("variance", fit.Variance) })
        {
            Assert.Equal(expected.GetProperty(name).GetDouble(), value, 9);
        }
    }

    [Fact]
    public void The_market_and_the_average_correlation_match_too()
    {
        Assert.Equal(Recorded.GetProperty("marketVariance").GetDouble(), StockStatistics.YearlyVariance(WeeklyReturns.Of(Index)), 9);
        var byDay = Index.ToDictionary(x => x.Day, x => x.Price);
        var fits = Recorded.GetProperty("shares").EnumerateArray().Select(x => StockStatistics.Measure("A", 1, Closes(x.GetProperty("closes")), byDay).Fit).OfType<StockFit>().Select(x => x.Weeks).ToList();
        Assert.Equal(Recorded.GetProperty("correlation").GetDouble(), Correlation.Average(fits), 9);
    }

    /// <summary>The share last traded on Tuesday: the index must be read on Tuesday too, or its jump on Thursday looks like a difference.</summary>
    [Fact]
    public void A_share_is_compared_with_the_index_of_its_own_days()
    {
        Dictionary<DateOnly, double> index = new() { [Sunday] = 100, [Sunday.AddDays(4)] = 100, [Sunday.AddDays(9)] = 110, [Sunday.AddDays(11)] = 150 };

        var pair = Assert.Single(WeeklyReturns.Pair([(Sunday.AddDays(4), 10), (Sunday.AddDays(9), 11)], index));

        Assert.Equal((0.1, 0.1), (Math.Round(pair.Own, 9), Math.Round(pair.Market, 9)));
    }

    [Fact]
    public void A_week_without_a_price_gives_no_return()
    {
        var index = Enumerable.Range(0, 30).ToDictionary(i => Sunday.AddDays(i), i => 100d + i);

        Assert.Empty(WeeklyReturns.Pair([(Sunday, 10), (Sunday.AddDays(15), 12)], index));
    }

    [Theory]
    [InlineData(1, StockRefusal.ShortHistory)]
    [InlineData(2, StockRefusal.ThinTrading)]
    [InlineData(3, StockRefusal.BrokenHistory)]
    [InlineData(4, StockRefusal.NoHistory)]
    public void A_history_that_cannot_be_used_is_refused_with_its_reason(int kind, StockRefusal reason)
    {
        var byDay = Index.ToDictionary(x => x.Day, x => x.Price);
        List<(DateOnly Day, double Price)> prices = [.. Index.Select((x, i) => (x.Day, 10 + i % 7 * 0.1))];
        prices = kind switch
        {
            1 => prices[^300..],
            2 => [.. prices.Select((x, i) => (x.Day, 10 + i / 3 % 7 * 0.1))],
            3 => [.. prices.Select((x, i) => (x.Day, i < 400 ? x.Price : x.Price / 2))],
            _ => []
        };

        Assert.Equal(reason, StockStatistics.Measure("AAA", 10, prices, byDay).Refusal);
    }

    /// <summary>All of the alpha seen is what chance would show, so none is believed; the cash and the market stay.</summary>
    [Fact]
    public void Luck_is_not_expected_to_repeat()
    {
        StockFit[] fits = [Fit("LUCK", 1.3, 1.5, 0.5), Fit("CALM", -0.1, 0.4, 1)];

        var risks = ExpectedReturns.Estimate(fits, 0.24, new Dictionary<string, double> { ["CALM"] = 0.05, ["LUCK"] = 0.4 });

        Assert.Equal(0.5 * 0.24 + 0.15, risks[0].ExpectedReturn, 9);
        Assert.Equal(0.24 + 0.05, risks[1].ExpectedReturn, 9);
    }

    [Fact]
    public void A_certain_alpha_is_believed_more_than_a_doubtful_one()
    {
        var risks = ExpectedReturns.Estimate([Fit("SURE", 0.4, 0.1, 0), Fit("VAGUE", 0.4, 0.4, 0), Fit("LOW", -0.5, 0.1, 0)], 0.24, new Dictionary<string, double>());

        Assert.InRange(risks[0].ExpectedReturn, 0.35, 0.4);
        Assert.InRange(risks[1].ExpectedReturn, 0.1, 0.25);
    }

    /// <summary>One wrong value of the index would spoil every share, so it is looked for there too.</summary>
    [Fact]
    public void A_wrong_value_in_a_series_is_noticed()
    {
        Assert.False(StockStatistics.HasBreak(Index));
        Assert.True(StockStatistics.HasBreak([.. Index, (Index[^1].Day.AddDays(1), Index[^1].Price / 100)]));
    }

    [Fact]
    public void Twenty_percent_a_year_is_a_little_less_in_simple_weeks() => Assert.Equal(0.18264, YearlyRate.ToModel(0.2), 5);

    private static StockFit Fit(string ticker, double alpha, double error, double beta) => new(ticker, 10, alpha, error, beta, 0.1, 0.2, []);

    private static List<(DateOnly Day, double Price)> Closes(JsonElement list) => [.. list.EnumerateArray().Select(x => (DateOnly.ParseExact(x[0].GetString()!, "yyyy-MM-dd"), x[1].GetDouble()))];
}
