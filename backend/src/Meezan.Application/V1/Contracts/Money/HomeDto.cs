using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Domain.Money.Rules;

namespace Meezan.Application.V1.Contracts.Money;

public sealed record HomeDto(
    bool Ready,
    IReadOnlyList<SetupStep> Pending,
    PeriodDto Period,
    decimal InHand,
    decimal Reserved,
    ThreeLimitsDto Limits,
    NextStepDto NextStep,
    IReadOnlyList<ExpenseDto> RecentExpenses,
    IReadOnlyList<decimal> MonthTrend,
    bool HasNotices,
    decimal? MonthlyShortfall = null);
