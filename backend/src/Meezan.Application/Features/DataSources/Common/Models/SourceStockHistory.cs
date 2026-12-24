using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="Points">Daily closes, oldest first, already corrected for splits by the source.</param>
/// <param name="Reason">What the source said when there are none.</param>
public sealed record SourceStockHistory(StockHistoryOutcome Outcome, IReadOnlyList<PricePoint> Points, string? Reason = null);
