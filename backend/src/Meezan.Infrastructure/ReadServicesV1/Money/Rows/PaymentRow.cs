using Meezan.Domain.Money;

namespace Meezan.Infrastructure.ReadServicesV1.Money.Rows;

internal sealed class PaymentRow
{
    public DateOnly ReceivedOn { get; init; }
    public PaymentKind Kind { get; init; }
    public decimal Amount { get; init; }
    public PaymentDestination Destination { get; init; }
}
