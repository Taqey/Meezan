using Meezan.Domain.Enums.Money;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class MovementRow
{
    public long Id { get; init; }
    public DateOnly MovedOn { get; init; }
    public SavingsMovementKind Kind { get; init; }
    public decimal InHandChange { get; init; }
    public decimal EmergencyChange { get; init; }
}
