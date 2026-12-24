using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Budget;

public sealed record LimitWarningResult(LimitWarningCode Code, decimal Over, decimal SavingsExpected, decimal SavingsTarget);
