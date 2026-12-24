using Meezan.Infrastructure.OldSchema.Primitives;

namespace Meezan.Infrastructure.OldSchema.Events;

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
