using Meezan.Domain.Money;

namespace Meezan.Infrastructure.ReadServicesV1.Money.Rows;

internal sealed class SavingsRow
{
    public SavingsKind Kind { get; init; }
    public decimal Amount { get; init; }
    public bool CountsForEmergency { get; init; }
}
