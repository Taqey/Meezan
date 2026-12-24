using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.MoneyFacts;

public sealed record PaymentFact(DateOnly On, PaymentKind Kind, decimal Amount, PaymentDestination Destination = PaymentDestination.Keep);
