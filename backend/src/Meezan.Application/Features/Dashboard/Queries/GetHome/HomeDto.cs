using Meezan.Application.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Budget;

namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

/// <param name="Division">How the money in hand is divided. Omitted before any money is recorded.</param>
public sealed record HomeDto(
    bool Ready,
    IReadOnlyList<SetupStep> Pending,
    PeriodDto Period,
    decimal InHand,
    ThreeLimitsDto Limits,
    NextStepDto NextStep,
    IReadOnlyList<ExpenseDto> RecentExpenses,
    IReadOnlyList<decimal> MonthTrend,
    bool HasNotices,
    decimal? MonthlyShortfall = null,
    MoneyDivisionDto? Division = null);
