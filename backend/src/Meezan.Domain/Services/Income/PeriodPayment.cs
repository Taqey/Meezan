using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

public sealed record PeriodPayment(PaymentKind Kind, decimal Amount, PaymentDestination Destination = PaymentDestination.Keep);
