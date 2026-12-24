using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class IndexHistory
{
    /// <summary>The value we show may be from the middle of a session.</summary>
    private const decimal Most = 0.02m;

    /// <summary>Why these cannot be the closes of the index that shows <paramref name="value"/>, or null. A similar index has another level, so this catches a wrong name.</summary>
    public static string? Doubt(IReadOnlyList<PricePoint> points, decimal? value, DateOnly? on)
    {
        if (points.Count == 0) return "no finished days at the source";
        if (value is not > 0 || on is null) return "no value of ours to check it with";
        var near = points.LastOrDefault(x => x.Day <= on);
        if (near == default) return $"the source starts on {points[0].Day:yyyy-MM-dd}, after our value";
        return Math.Abs(near.Price / value.Value - 1) <= Most ? null : $"it was {near.Price:0.##} on {near.Day:yyyy-MM-dd} and we show {value:0.##}";
    }
}
