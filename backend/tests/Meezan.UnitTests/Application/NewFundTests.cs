using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Domain.Enums.Money;

namespace Meezan.UnitTests.Application;

/// <summary>A fund that was just added has one price, or none, so no return and no FairScore.</summary>
public sealed class NewFundTests
{
    private static readonly FundCard[] Funds = [Card("NEW", null, null), Card("OLD", -5, 40), Card("YOUNG", 30, null), Card("BEST", 10, 90)];

    [Fact]
    public void It_is_last_in_the_list_and_among_the_similar()
    {
        Assert.Equal(["YOUNG", "BEST", "OLD", "NEW"], Funds.By(FundSort.ReturnYtd).Select(x => x.Code));
        Assert.Equal("NEW", Funds.LikeThis(Funds[1]).Last().Code);
        Assert.Null(Funds[0].ToRow().Metric);
    }

    [Fact]
    public void It_is_not_recommended_until_it_can_be_measured()
    {
        Assert.Equal(["BEST", "OLD", "YOUNG"], FundPicks.For(AssetClass.Gold, shariahOnly: false, Funds).Select(x => x.Code));
        Assert.Empty(FundPicks.For(AssetClass.Gold, shariahOnly: false, [Funds[0]]));
    }

    private static FundCard Card(string code, decimal? thisYear, decimal? score) => new(code, code, code, null, "gold", false, "EGP", null, thisYear, 1, score);
}
