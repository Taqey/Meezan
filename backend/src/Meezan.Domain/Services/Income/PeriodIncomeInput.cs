namespace Meezan.Domain.Services.Income;

/// <param name="IsSalaried">Only a salary is known before it arrives.</param>
/// <param name="CarriedOver">What was left of the previous period and stayed with the user.</param>
public sealed record PeriodIncomeInput(bool IsSalaried, bool IsFirst, decimal Share, decimal UsualIncome, IReadOnlyCollection<PeriodPayment> Payments, decimal CarriedOver = 0);
