using Meezan.Domain.Money.Rules;

namespace Meezan.Application.V1.Contracts.Money;

public sealed record LimitWarningDto(
    LimitWarningCode Code,
    decimal Over,
    decimal SavingsExpected,
    decimal SavingsTarget);
