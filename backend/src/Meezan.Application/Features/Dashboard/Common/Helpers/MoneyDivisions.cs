using Meezan.Application.Features.Dashboard.Queries.GetHome;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Common.Helpers;

public static class MoneyDivisions
{
    /// <summary>Nothing is divided before any money is recorded.</summary>
    public static MoneyDivisionDto? Of(MoneyPicture picture)
    {
        if (picture.Income <= 0) return null;
        var (reserved, emergency, left, toCover) = picture.Division;
        var isFull = picture.Transfer.Facts.Count == 0 && picture.MovedToSavings == 0;
        return new(
            reserved,
            left,
            isFull ? null : new(emergency, picture.MovedToSavings, picture.Transfer.Percent, picture.EmergencyFacts),
            toCover > 0 ? toCover : null);
    }
}
