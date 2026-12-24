using Meezan.Domain.Entities.Funds;

namespace Meezan.Application.Features.Funds.Common.Helpers;

public static class CategoryTree
{
    /// <summary>True when the first category is the second one or sits anywhere under it.</summary>
    public static bool IsInside(FundCategory category, FundCategory ancestor, IReadOnlyCollection<FundCategory> all)
    {
        var byId = all.ToDictionary(c => c.Id);
        for (var at = category; at is not null; at = at.ParentId is { } parent ? byId.GetValueOrDefault(parent) : null)
        {
            if (at.Id == ancestor.Id) return true;
        }

        return false;
    }
}
