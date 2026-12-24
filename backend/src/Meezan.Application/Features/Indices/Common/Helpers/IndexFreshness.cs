using Meezan.Application.Common;

namespace Meezan.Application.Features.Indices.Common.Helpers;

/// <summary>A change belongs to one trading day. An index that did not move with the others has no change to show, which is not the same as 0.</summary>
public static class IndexFreshness
{
    /// <summary>Longer than any holiday of the exchange.</summary>
    private const int LongestBreak = 10;

    public static decimal? ChangeOf(decimal? changePct, DateTime? asOf, DateTime? newest, DateOnly today) =>
        asOf is { } at && newest is { } last && CairoTime.DayOf(at) >= CairoTime.DayOf(last) && CairoTime.DayOf(at).AddDays(LongestBreak) >= today ? changePct : null;

    /// <summary>
    /// When the value was reached. The source's own time wins. Without one, the same value to the hundredth as on an earlier day is
    /// an old value served again, so it keeps its old time.
    /// </summary>
    public static DateTime TimeOf(decimal value, DateTime? tradedAt, decimal? storedValue, DateTime? storedAt, DateTime now) =>
        tradedAt ?? (storedValue == value && storedAt is { } at ? at : now);
}
