using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;

namespace Meezan.Seed.Market;

/// <summary>Where a fund sits in the tree when the tool runs again over a database that is already filled.</summary>
public static class FundPlacement
{
    /// <summary>What the source says. A place an admin chose stays; one the source calls manual has nobody's name on it and is written again.</summary>
    public static void Place(Fund fund, int categoryId, bool byHand, DateTime now)
    {
        if (fund.Category is { Origin: AssignmentOrigin.Manual, AssignedBy: not null }) return;
        fund.Category ??= new FundCategoryAssignment { AssignedAt = now };
        fund.Category.FundCategoryId = categoryId;
        fund.Category.Origin = byHand ? AssignmentOrigin.Manual : AssignmentOrigin.Auto;
    }

    /// <summary>The owner's own choice for a fund the source gives no class. It counts as made by hand, so no refresh moves it; only an admin's choice of a real class beats it.</summary>
    /// <param name="unsortedId">The group that means "no class yet". Leaving a fund there is not a choice.</param>
    public static void Choose(Fund fund, int categoryId, int unsortedId, DateTime now)
    {
        if (fund.Category is { Origin: AssignmentOrigin.Manual, AssignedBy: not null } chosen && chosen.FundCategoryId != unsortedId) return;
        fund.Category ??= new FundCategoryAssignment();
        if (fund.Category.FundCategoryId != categoryId) fund.Category.AssignedAt = now;
        (fund.Category.FundCategoryId, fund.Category.Origin, fund.Category.AssignedBy) = (categoryId, AssignmentOrigin.Manual, null);
    }

    /// <summary>
    /// Passive funds are divided by index, so one that still sits on the group itself goes to the leaf of its index, even when an admin put it on the group: it stays passive and stays theirs.
    /// </summary>
    /// <param name="leaves">Id of the leaf by the id of its index.</param>
    /// <returns>False when the fund is on the group and follows no index we have a leaf for.</returns>
    public static bool Divide(Fund fund, int groupId, IReadOnlyDictionary<int, int> leaves)
    {
        if (fund.Category?.FundCategoryId != groupId) return true;
        if (fund.TracksIndexId is not { } index || !leaves.TryGetValue(index, out var leaf)) return false;
        fund.Category.FundCategoryId = leaf;
        return true;
    }
}
