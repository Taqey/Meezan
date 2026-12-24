using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Infrastructure.DataSources.Stocks.History;

internal sealed class StockPriceGaps(IPriceSeriesReadService prices) : IStockPriceGaps
{
    public async Task<StockGapsResult> CompareAsync(string ticker, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default) =>
        points.Count == 0 ? new([], [], []) : StockHistory.Compare(await prices.ReadAsync(PriceSeriesKind.Stock, ticker, points[0].Day, points[^1].Day, cancellationToken), points);
}
