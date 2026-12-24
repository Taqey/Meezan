using Meezan.Application.Features.Assistant.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Domain.Enums.Money;

namespace Meezan.UnitTests.Application;

/// <summary>What happens to an equity fund the owner made active although the source gives it no class (2026-12-24).</summary>
public sealed class ActiveFundTests
{
    private static readonly FundCategory[] Tree =
    [
        new() { Id = 1, Slug = "equity", NameAr = "", NameEn = "" },
        new() { Id = 2, Slug = "equity-active", ParentId = 1, NameAr = "", NameEn = "" },
    ];

    [Theory]
    [InlineData(2, AssignmentOrigin.Manual, 2)]
    [InlineData(null, AssignmentOrigin.Auto, 1)]
    public void A_refresh_keeps_the_choice_and_never_guesses_active(int? before, AssignmentOrigin origin, int after)
    {
        var fund = new Fund { Code = "X", OfficialNameAr = "x", Category = before is { } id ? new FundCategoryAssignment { FundCategoryId = id, Origin = origin } : null };
        var source = new SourceFund(1, "X", "صندوق النمو", "Growth Fund", "equity", "EGP", null, true, null, null, null, null, null, null, null, null, null, null, null, null, null);

        FundUpdate.ApplyCategory(fund, source, Tree, [], DateTime.UnixEpoch);

        Assert.Equal(after, fund.Category!.FundCategoryId);
    }

    [Theory]
    [InlineData("equity")]
    [InlineData("equity-active")]
    public void It_is_a_growth_fund_with_or_without_the_class(string category)
    {
        FundCard[] funds = [Card("A", category, true)];

        Assert.Single(FundPicks.For(AssetClass.Sat, true, funds));
        Assert.Empty(FundPicks.For(AssetClass.Core, true, funds));
    }

    [Fact]
    public void Its_similar_funds_are_the_active_ones_of_its_kind()
    {
        FundCard[] funds = [Card("BEF", "equity-active", true), Card("NHF", "equity-active", true), Card("PHF", "equity-active", false), Card("ASO", "equity-active", true, "EGX33"), Card("BWA", "equity-passive-egx33", true, "EGX33")];

        Assert.Equal(["NHF"], funds.LikeThis(funds[0]).Select(x => x.Code));
    }

    private static FundCard Card(string code, string category, bool isShariah, string? index = null) => new(code, code, code, null, category, isShariah, "EGP", index, null, null, null);
}
