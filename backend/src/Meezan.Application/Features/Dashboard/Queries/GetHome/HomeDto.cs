using Meezan.Application.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Budget;

namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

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
