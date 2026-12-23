namespace Meezan.Domain.Money.Rules;

public sealed record PeriodPayment(PaymentKind Kind, decimal Amount, PaymentDestination Destination = PaymentDestination.Keep);
