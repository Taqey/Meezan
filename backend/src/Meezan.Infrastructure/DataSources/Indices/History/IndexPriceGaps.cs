using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Infrastructure.DataSources.Indices.History;

internal sealed class IndexPriceGaps(IPriceSeriesReadService prices) : IIndexPriceGaps
{
    private const decimal Rounding = 0.001m;

    public async Task<PriceGapsResult> CompareAsync(string code, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default)
    {
        if (points.Count == 0) return new([], []);
        var ours = (await prices.ReadAsync(PriceSeriesKind.Index, code, points[0].Day, points[^1].Day, cancellationToken)).ToDictionary(x => x.Day, x => x.Price);
        return new([.. points.Where(x => !ours.ContainsKey(x.Day))], [.. points.Where(x => ours.TryGetValue(x.Day, out var held) && Math.Abs(x.Price / held - 1) > Rounding)]);
    }
}
