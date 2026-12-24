using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Infrastructure.DataSources.Funds;

internal sealed class PriceGaps(IPriceSeriesReadService prices) : IPriceGaps
{
    public async Task<PriceGapsResult> CompareAsync(string fundCode, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default)
    {
        if (points.Count == 0) return new([], []);
        var ours = (await prices.ReadAsync(PriceSeriesKind.Fund, fundCode, points[0].Day, points[^1].Day, cancellationToken)).ToDictionary(p => p.Day, p => p.Price);
        return new([.. points.Where(p => !ours.ContainsKey(p.Day))], [.. points.Where(p => ours.TryGetValue(p.Day, out var price) && decimal.Round(price, 4) != decimal.Round(p.Price, 4))]);
    }
}
