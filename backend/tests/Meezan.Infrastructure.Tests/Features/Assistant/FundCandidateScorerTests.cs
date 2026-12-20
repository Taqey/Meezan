using Meezan.Application.Features.Assistant.Models.Candidates;
using Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Tests.Features.Assistant;

public sealed class FundCandidateScorerTests
{
    [Fact]
    public void ScoreAndRank_Uses3YLongTerm_AndOrdersByFairScoreDescending()
    {
        var low = new CandidateRaw(
            new FundListItemDto { Id = 1, TotalScore = 50m },
            [],
            new DateTime(2022, 1, 1),
            new DateTime(2026, 6, 1),
            100m,
            YtdReturnPct: 5m,
            OneYearReturnPct: 10m,
            ThreeYearReturnPct: 30m,
            SinceInceptionReturnPct: 40m,
            AgeDays: 1600);

        var high = new CandidateRaw(
            new FundListItemDto { Id = 2, TotalScore = 80m },
            [],
            new DateTime(2022, 1, 1),
            new DateTime(2026, 6, 1),
            150m,
            YtdReturnPct: 20m,
            OneYearReturnPct: 35m,
            ThreeYearReturnPct: 90m,
            SinceInceptionReturnPct: 110m,
            AgeDays: 1600);

        var scored = FundCandidateScorer.ScoreAndRank([low, high]);

        Assert.Equal(2, scored.Count);
        Assert.Equal(2, scored[0].Raw.Fund.Id);
        Assert.Equal("آخر 3 سنوات", scored[0].LongTermLabelAr);
        Assert.Equal(90m, scored[0].LongTermReturnPct);
        Assert.False(scored[0].IsNewFund);
        Assert.True(scored[0].FairScore > scored[1].FairScore);
    }

    [Fact]
    public void ScoreAndRank_UsesMajorityStartFallback_WhenFewerThanTwoHave3Y()
    {
        var histA = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2025, 1, 1), Price = 100m },
            new() { Date = new DateTime(2026, 6, 1), Price = 120m }
        };
        var histB = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2025, 6, 1), Price = 100m },
            new() { Date = new DateTime(2026, 6, 1), Price = 150m }
        };

        var a = new CandidateRaw(
            new FundListItemDto { Id = 1, TotalScore = 10m },
            histA,
            new DateTime(2025, 1, 1),
            new DateTime(2026, 6, 1),
            120m,
            YtdReturnPct: 10m,
            OneYearReturnPct: 20m,
            ThreeYearReturnPct: null,
            SinceInceptionReturnPct: 20m,
            AgeDays: 516);

        var b = new CandidateRaw(
            new FundListItemDto { Id = 2, TotalScore = 10m },
            histB,
            new DateTime(2025, 6, 1),
            new DateTime(2026, 6, 1),
            150m,
            YtdReturnPct: 10m,
            OneYearReturnPct: 20m,
            ThreeYearReturnPct: null,
            SinceInceptionReturnPct: 50m,
            AgeDays: 365);

        var scored = FundCandidateScorer.ScoreAndRank([a, b]);

        Assert.Equal(2, scored[0].Raw.Fund.Id);
        Assert.Equal("آخر سنة", scored[0].LongTermLabelAr);
        Assert.NotNull(scored[0].MajorityPeriodReturnPct);
        Assert.NotNull(scored[1].MajorityPeriodReturnPct);
        Assert.True(scored[0].FairScore > scored[1].FairScore);
    }

    [Fact]
    public void ScoreAndRank_MarksNewFundAndFormatsSinceInceptionLabel()
    {
        var newFund = new CandidateRaw(
            new FundListItemDto { Id = 10, TotalScore = 5m },
            [],
            new DateTime(2026, 3, 1),
            new DateTime(2026, 6, 1),
            105m,
            YtdReturnPct: 5m,
            OneYearReturnPct: null,
            ThreeYearReturnPct: null,
            SinceInceptionReturnPct: 5m,
            AgeDays: 92);

        var scored = FundCandidateScorer.ScoreAndRank([newFund]);

        Assert.Single(scored);
        Assert.True(scored[0].IsNewFund);
        Assert.Equal("منذ التأسيس (2026)", scored[0].LongTermLabelAr);
        Assert.Equal(5m, scored[0].LongTermReturnPct);
    }
}
