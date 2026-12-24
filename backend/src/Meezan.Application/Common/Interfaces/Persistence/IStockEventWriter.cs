using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Interfaces.Persistence;

public interface IStockEventWriter
{
    /// <summary>Adds or corrects events, and removes coming dividends of the checked shares that the source no longer states.</summary>
    Task RecordAsync(IReadOnlyCollection<StockEvent> events, IReadOnlyCollection<string> checkedTickers, DateTime seenAt, CancellationToken cancellationToken = default);
}
