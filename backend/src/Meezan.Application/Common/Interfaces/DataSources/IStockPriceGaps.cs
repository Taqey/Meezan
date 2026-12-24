using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IStockPriceGaps
{
    /// <summary>Which of these closes we do not have, and which differ from ours.</summary>
    Task<StockGapsResult> CompareAsync(string ticker, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default);
}
