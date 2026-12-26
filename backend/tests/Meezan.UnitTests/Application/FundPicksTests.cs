using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;

namespace Meezan.UnitTests.Application;

public sealed class FundPicksTests
{
    private static readonly FundCard[] Funds =
    [
        Card("EQ_ACT", "equity-active", 50, 99, isShariah: true),
        Card("SEC_CON1", "sector-consumer", 30, 80),
        Card("SEC_CON2", "sector-consumer", 25, 60),
        Card("SEC_FIN", "sector-financial", 45, 90),
        Card("SEC_TECH", "sector-technology", 40, 85),
        Card("SEC_RE", "sector-real-estate", 35, 70),
        Card("SEC_IND", "sector-industrial", 20, 50),
        Card("SEC_IPO", "sector-ipo", 15, 40),
    ];

    [Fact]
    public void Sat_only_picks_dedicated_sector_funds_never_general_equity()
    {
        var picks = FundPicks.For(AssetClass.Sat, shariahOnly: false, Funds, RiskBand.Growth).ToList();

        Assert.DoesNotContain(picks, f => f.Category == "equity-active");
        Assert.All(picks, f => Assert.StartsWith("sector-", f.Category, StringComparison.Ordinal));
    }

    [Fact]
    public void Conservative_sat_picks_defensive_consumer_sectors_only()
    {
        var picks = FundPicks.For(AssetClass.Sat, shariahOnly: false, Funds, RiskBand.Conservative).Select(f => f.Code).ToList();

        Assert.Equal(["SEC_CON1", "SEC_CON2"], picks);
    }

    [Fact]
    public void Growth_sat_picks_offensive_sectors_only()
    {
        var picks = FundPicks.For(AssetClass.Sat, shariahOnly: false, Funds, RiskBand.Growth).Select(f => f.Code).ToList();

        Assert.Equal(["SEC_FIN", "SEC_TECH", "SEC_RE", "SEC_IND", "SEC_IPO"], picks);
    }

    [Fact]
    public void Balanced_sat_splits_between_defensive_and_offensive_sectors()
    {
        var picks = FundPicks.For(AssetClass.Sat, shariahOnly: false, Funds, RiskBand.Balanced).Select(f => f.Code).ToList();

        Assert.Equal(["SEC_CON1", "SEC_FIN", "SEC_CON2", "SEC_TECH", "SEC_RE", "SEC_IND"], picks);
    }

    [Fact]
    public void Shariah_only_does_not_silently_hide_sector_funds()
    {
        var picks = FundPicks.For(AssetClass.Sat, shariahOnly: true, Funds, RiskBand.Balanced).ToList();

        Assert.NotEmpty(picks);
        Assert.Equal("SEC_CON1", picks[0].Code);
        Assert.Equal("SEC_FIN", picks[1].Code);
    }

    private static FundCard Card(string code, string category, decimal ytd, decimal score, bool isShariah = false) =>
        new(code, code, code, null, category, isShariah, "EGP", null, ytd, 1, score);
}
