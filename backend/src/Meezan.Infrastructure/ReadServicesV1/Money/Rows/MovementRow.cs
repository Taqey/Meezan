using Meezan.Domain.Money;

namespace Meezan.Infrastructure.ReadServicesV1.Money.Rows;

internal sealed class MovementRow
{
    public DateOnly MovedOn { get; init; }
    public SavingsMovementKind Kind { get; init; }
    public decimal InHandChange { get; init; }
}
