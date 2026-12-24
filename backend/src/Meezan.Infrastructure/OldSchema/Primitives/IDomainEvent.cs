namespace Meezan.Infrastructure.OldSchema.Primitives;

public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredOnUtc { get; }
}
