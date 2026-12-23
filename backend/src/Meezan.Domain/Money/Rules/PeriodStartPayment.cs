namespace Meezan.Domain.Money.Rules;

/// <summary>The latest payment that starts a month: a salary, a job or an owner's draw.</summary>
public sealed record PeriodStartPayment(PaymentKind Kind, DateOnly On);
