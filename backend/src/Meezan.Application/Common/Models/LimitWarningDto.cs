using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Common.Models;

public sealed record LimitWarningDto(
    LimitWarningCode Code,
    decimal Over,
    decimal SavingsExpected,
    decimal SavingsTarget);
