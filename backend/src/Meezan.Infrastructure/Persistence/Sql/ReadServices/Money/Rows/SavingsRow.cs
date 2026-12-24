using Meezan.Domain.Enums.Money;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class SavingsRow
{
    public SavingsKind Kind { get; init; }
    public decimal Amount { get; init; }
    public bool CountsForEmergency { get; init; }
}
