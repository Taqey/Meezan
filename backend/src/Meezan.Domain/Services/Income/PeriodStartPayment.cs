using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Income;

/// <summary>The latest payment that starts a month: a salary, a job or an owner's draw.</summary>
public sealed record PeriodStartPayment(PaymentKind Kind, DateOnly On);
