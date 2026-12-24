using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IStockPriceGaps
{
    /// <summary>How our closes from that day on stand beside these: what is missing, what differs, and whether a correction explains it.</summary>
    Task<StockGapsResult> CompareAsync(string ticker, DateOnly from, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default);
}
