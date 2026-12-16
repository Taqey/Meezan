using Meezan.Domain.Primitives;

namespace Meezan.Domain.Events;

public sealed record StockDeactivatedDomainEvent(
    int StockId,
    string Ticker,
    string Reason,
    Guid EventId,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public StockDeactivatedDomainEvent(int stockId, string ticker, string reason)
        : this(stockId, ticker, reason, Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}
