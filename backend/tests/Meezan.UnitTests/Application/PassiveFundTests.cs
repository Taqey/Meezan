using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Enums.Funds;

namespace Meezan.UnitTests.Application;

/// <summary>Passive funds are divided by index (owner, 2026-12-24).</summary>
public sealed class PassiveFundTests
{
    private static readonly FundCategory[] Tree =
    [
        Node(1, "equity", null), Node(2, "equity-active", 1), Node(3, "equity-passive", 1), Node(4, "equity-passive-egx30", 3), Node(5, "equity-passive-egx33", 3),
    ];

    private static readonly MarketIndex[] Indices = [new() { Id = 30, Code = "EGX30", OfficialNameAr = "EGX 30", NameAr = "EGX 30", NameEn = "EGX 30" }];

    [Theory]
    [InlineData(null, AssignmentOrigin.Auto, 4)]
    [InlineData(1, AssignmentOrigin.Auto, 4)]
    [InlineData(3, AssignmentOrigin.Auto, 4)]
    [InlineData(4, AssignmentOrigin.Auto, 4)]
    [InlineData(5, AssignmentOrigin.Auto, 5)]
    [InlineData(2, AssignmentOrigin.Auto, 2)]
    [InlineData(3, AssignmentOrigin.Manual, 3)]
    public void A_refresh_only_goes_deeper_and_leaves_people_alone(int? before, AssignmentOrigin origin, int after)
    {
        var fund = new Fund { Code = "X", OfficialNameAr = "x", Category = before is { } id ? new FundCategoryAssignment { FundCategoryId = id, Origin = origin } : null };

        FundUpdate.ApplyCategory(fund, Source("EGX30 Fund"), Tree, Indices, DateTime.UnixEpoch);

        Assert.Equal((after, before == after ? null : 30), (fund.Category!.FundCategoryId, fund.TracksIndexId));
    }

    [Fact]
    public void A_name_without_an_index_never_pulls_a_fund_out_of_its_leaf()
    {
        var fund = new Fund { Code = "X", OfficialNameAr = "x", Category = new FundCategoryAssignment { FundCategoryId = 4 } };

        FundUpdate.ApplyCategory(fund, Source("Growth Fund"), Tree, Indices, DateTime.UnixEpoch);

        Assert.Equal(4, fund.Category.FundCategoryId);
    }

    [Fact]
    public void The_group_counts_each_fund_of_its_indices_once()
    {
        FundCategoryNode[] nodes = [new("equity", null, "", null), new("equity-passive", "equity", "", null), new("equity-passive-egx30", "equity-passive", "", null), new("equity-passive-egx33", "equity-passive", "", null)];
        FundCard[] funds = [Card("A", "equity-passive-egx30", "EGX30", false), Card("B", "equity-passive-egx33", "EGX33", true), Card("C", "equity-passive-egx33", "EGX33", true)];

        var counts = FundTree.WithCounts(nodes, funds).ToDictionary(x => x.Slug, x => (x.Count, x.ShariahCount));

        Assert.Equal([(3, 2), (3, 2), (1, 0), (2, 2)], nodes.Select(x => counts[x.Slug]));
        Assert.Equal(["C"], funds.LikeThis(funds[1]).Select(x => x.Code));
    }

    private static FundCategory Node(int id, string slug, int? parent) => new() { Id = id, Slug = slug, ParentId = parent, NameAr = slug, NameEn = slug };

    private static FundCard Card(string code, string category, string index, bool isShariah) => new(code, code, code, null, category, isShariah, "EGP", index, null, null, null);

    private static SourceFund Source(string name) =>
        new(1, "X", "صندوق", name, "equity", "EGP", null, true, null, null, null, null, null, null, null, null, null, null, null, null, null);
}
