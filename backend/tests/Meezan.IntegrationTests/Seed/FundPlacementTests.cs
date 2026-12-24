using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Seed.Market;
using Meezan.Seed.Reference;

namespace Meezan.IntegrationTests.Seed;

/// <summary>Running the tool again moves the passive funds of a filled database to the leaf of their index.</summary>
public sealed class FundPlacementTests
{
    private const int Equity = 1, Active = 2, Group = 3, Egx30 = 4, Egx33 = 5;
    private static readonly Dictionary<int, int> Leaves = new() { [30] = Egx30, [33] = Egx33 };

    [Fact]
    public void The_source_places_a_fund_unless_an_admin_did()
    {
        var (fresh, old, chosen) = (Sample(null), Sample(Group, AssignmentOrigin.Manual), Sample(Active, AssignmentOrigin.Manual, "admin"));

        foreach (var fund in new[] { fresh, old, chosen }) FundPlacement.Place(fund, Egx33, byHand: true, DateTime.UnixEpoch);

        Assert.Equal([Egx33, Egx33, Active], new[] { fresh, old, chosen }.Select(x => x.Category!.FundCategoryId));
        Assert.Equal("admin", chosen.Category!.AssignedBy);
    }

    [Fact]
    public void What_is_left_on_the_group_goes_to_the_leaf_of_its_index()
    {
        var (byAdmin, elsewhere, unknown) = (Sample(Group, AssignmentOrigin.Manual, "admin", 30), Sample(Active, tracks: 33), Sample(Group));

        Assert.Equal([true, true, false], new[] { byAdmin, elsewhere, unknown }.Select(x => FundPlacement.Divide(x, Group, Leaves)));

        Assert.Equal([Egx30, Active, Group], new[] { byAdmin, elsewhere, unknown }.Select(x => x.Category!.FundCategoryId));
        Assert.Equal((AssignmentOrigin.Manual, "admin"), (byAdmin.Category!.Origin, byAdmin.Category.AssignedBy));
    }

    [Fact]
    public void The_owners_choice_counts_as_made_by_hand_and_only_a_real_class_by_an_admin_beats_it()
    {
        Fund[] funds = [Sample(null), Sample(Equity), Sample(Equity, AssignmentOrigin.Manual, "admin"), Sample(Egx30, AssignmentOrigin.Manual, "admin")];

        foreach (var fund in funds) FundPlacement.Choose(fund, Active, Equity, DateTime.UnixEpoch);

        Assert.Equal([Active, Active, Active, Egx30], funds.Select(x => x.Category!.FundCategoryId));
        Assert.All(funds, x => Assert.Equal(AssignmentOrigin.Manual, x.Category!.Origin));
        Assert.Equal([null, null, null, "admin"], funds.Select(x => x.Category!.AssignedBy));
    }

    [Fact]
    public void The_owner_made_seven_funds_active_and_no_others()
    {
        var ids = new[] { "equity-active" }.ToDictionary(x => x, _ => Active);

        var choices = FundCategoryMap.OwnerChoices(ids);

        Assert.Equal(["ATE", "AXF", "BEF", "BM4", "EBK", "NHE", "TAM"], choices.Keys.Order());
        Assert.All(choices.Values, x => Assert.Equal(Active, x));
    }

    private static Fund Sample(int? category, AssignmentOrigin origin = AssignmentOrigin.Auto, string? by = null, int? tracks = null) => new()
    {
        Code = "X",
        OfficialNameAr = "x",
        TracksIndexId = tracks,
        Category = category is { } id ? new FundCategoryAssignment { FundCategoryId = id, Origin = origin, AssignedBy = by } : null,
    };
}
