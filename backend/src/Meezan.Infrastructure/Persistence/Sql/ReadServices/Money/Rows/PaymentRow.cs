using Meezan.Domain.Enums.Money;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class PaymentRow
{
    public DateOnly ReceivedOn { get; init; }
    public PaymentKind Kind { get; init; }
    public decimal Amount { get; init; }
    public PaymentDestination Destination { get; init; }
}
