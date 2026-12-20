using Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;
using Meezan.Application.Features.Funds.Classification.Dtos;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Infrastructure.Tests.Features.Assistant;

public sealed class FundBucketCandidateFilterTests
{
    private static FundListItemDto MakeFund(int id, string typeSlug, bool isIslamic, string leafSlug = "") => new()
    {
        Id = id,
        TypeSlug = typeSlug,
        IsIslamic = isIslamic,
        EffectiveClassification = string.IsNullOrEmpty(leafSlug)
            ? null
            : new EffectiveClassificationDto { LeafSlug = leafSlug }
    };

    [Fact]
    public void SelectCandidates_Fi_FiltersMoneyMarketAndFixedIncome_RespectingHalal()
    {
        var funds = new[]
        {
            MakeFund(1, "money_market", isIslamic: true),
            MakeFund(2, "fixed_income", isIslamic: false),
            MakeFund(3, "equity", isIslamic: true)
        };

        var halalSelection = FundBucketCandidateFilter.SelectCandidates("fi", funds, halalOnly: true);
        Assert.Single(halalSelection.Candidates);
        Assert.Equal(1, halalSelection.Candidates[0].Id);
        Assert.Contains("الشرعية", halalSelection.ReasonAr);

        var allSelection = FundBucketCandidateFilter.SelectCandidates("fi", funds, halalOnly: false);
        Assert.Equal(2, allSelection.Candidates.Count);
    }

    [Fact]
    public void SelectCandidates_CapitalPreservation_HalalFallsBackToMoneyMarketOrFixedIncome()
    {
        var funds = new[]
        {
            MakeFund(1, "capital_preservation", isIslamic: false),
            MakeFund(2, "money_market", isIslamic: true),
            MakeFund(3, "equity", isIslamic: true)
        };

        var selection = FundBucketCandidateFilter.SelectCandidates("capital_preservation", funds, halalOnly: true);

        Assert.Single(selection.Candidates);
        Assert.Equal(2, selection.Candidates[0].Id);
        Assert.Contains("أقرب بديل متوافق مع الشريعة", selection.ReasonAr);
    }

    [Fact]
    public void SelectCandidates_BalancedAndGold_FilterByTypeSlug()
    {
        var funds = new[]
        {
            MakeFund(1, "balanced", isIslamic: true),
            MakeFund(2, "gold", isIslamic: true),
            MakeFund(3, "gold", isIslamic: false)
        };

        var balanced = FundBucketCandidateFilter.SelectCandidates("balanced", funds, halalOnly: false);
        Assert.Single(balanced.Candidates);
        Assert.Equal(1, balanced.Candidates[0].Id);

        var halalGold = FundBucketCandidateFilter.SelectCandidates("gold", funds, halalOnly: true);
        Assert.Single(halalGold.Candidates);
        Assert.Equal(2, halalGold.Candidates[0].Id);
        Assert.Contains("شرعي", halalGold.ReasonAr);
    }

    [Fact]
    public void SelectCandidates_Core_PrefersIndexLeaves_ThenFallsBackToEquity()
    {
        var withIndex = new[]
        {
            MakeFund(1, "equity", isIslamic: true, leafSlug: "index-egx30"),
            MakeFund(2, "equity", isIslamic: true, leafSlug: "active")
        };

        var indexSelection = FundBucketCandidateFilter.SelectCandidates("core", withIndex, halalOnly: true);
        Assert.Single(indexSelection.Candidates);
        Assert.Equal(1, indexSelection.Candidates[0].Id);

        var withoutIndex = new[]
        {
            MakeFund(2, "equity", isIslamic: true, leafSlug: "active"),
            MakeFund(3, "money_market", isIslamic: true)
        };

        var fallbackSelection = FundBucketCandidateFilter.SelectCandidates("core", withoutIndex, halalOnly: true);
        Assert.Single(fallbackSelection.Candidates);
        Assert.Equal(2, fallbackSelection.Candidates[0].Id);
    }

    [Fact]
    public void SelectCandidates_Sat_PrefersSector_ThenFallsBackToActiveIslamic()
    {
        var withSector = new[]
        {
            MakeFund(1, "equity", isIslamic: false, leafSlug: "sector-real-estate"),
            MakeFund(2, "equity", isIslamic: true, leafSlug: "active")
        };

        var sectorSelection = FundBucketCandidateFilter.SelectCandidates("sat", withSector, halalOnly: true);
        Assert.Single(sectorSelection.Candidates);
        Assert.Equal(1, sectorSelection.Candidates[0].Id);

        var withoutSector = new[]
        {
            MakeFund(2, "equity", isIslamic: true, leafSlug: "active"),
            MakeFund(3, "equity", isIslamic: false, leafSlug: "active")
        };

        var activeIslamicSelection = FundBucketCandidateFilter.SelectCandidates("sat", withoutSector, halalOnly: true);
        Assert.Single(activeIslamicSelection.Candidates);
        Assert.Equal(2, activeIslamicSelection.Candidates[0].Id);
    }
}
