namespace Meezan.Domain.Money.Rules;

/// <param name="CarriedOver">What was left of the previous period and stayed with the user.</param>
public sealed record PeriodIncomeInput(bool IsFirst, decimal Share, decimal UsualIncome, IReadOnlyCollection<PeriodPayment> Payments, decimal CarriedOver = 0);
