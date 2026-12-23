namespace Meezan.Domain.Money.Rules.Facts;

public sealed record PaymentFact(DateOnly On, PaymentKind Kind, decimal Amount, PaymentDestination Destination = PaymentDestination.Keep);
