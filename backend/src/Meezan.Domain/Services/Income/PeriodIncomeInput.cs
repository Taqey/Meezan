namespace Meezan.Domain.Services.Income;

/// <param name="CarriedOver">What was left of the previous period and stayed with the user.</param>
public sealed record PeriodIncomeInput(IReadOnlyCollection<PeriodPayment> Payments, decimal CarriedOver = 0);
