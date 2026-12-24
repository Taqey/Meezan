using Meezan.Infrastructure.OldSchema.Primitives;

namespace Meezan.Infrastructure.OldSchema.Events;

public sealed record HoldingUpdatedDomainEvent(
    int HoldingId,
    string UserId,
    string Bucket,
    decimal CurrentValueEgp,
    Guid EventId,
    DateTime OccurredOnUtc) : IDomainEvent
{
    public HoldingUpdatedDomainEvent(int holdingId, string userId, string bucket, decimal currentValueEgp)
        : this(holdingId, userId, bucket, currentValueEgp, Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}
