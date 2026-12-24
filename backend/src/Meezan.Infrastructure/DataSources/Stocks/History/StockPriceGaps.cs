using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Infrastructure.DataSources.Stocks.History;

internal sealed class StockPriceGaps(IPriceSeriesReadService prices) : IStockPriceGaps
{
    public async Task<StockGapsResult> CompareAsync(string ticker, DateOnly from, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default) =>
        HistoryComparer.Compare(await prices.ReadAsync(PriceSeriesKind.Stock, ticker, from, DateOnly.MaxValue, cancellationToken), points);
}
