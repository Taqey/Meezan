using Meezan.Infrastructure.OldSchema.Primitives;

namespace Meezan.Infrastructure.OldSchema.Events;

public sealed record StockSectorAssignedDomainEvent(
    int StockId,
    string Ticker,
    int? SectorId,
    bool IsManual,
    Guid EventId,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public StockSectorAssignedDomainEvent(int stockId, string ticker, int? sectorId, bool isManual)
        : this(stockId, ticker, sectorId, isManual, Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}
