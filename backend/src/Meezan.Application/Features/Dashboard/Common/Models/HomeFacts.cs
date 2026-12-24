using Meezan.Application.Features.Expenses.Common.Dtos;
using Meezan.Application.Features.Expenses.Common.Models;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Common.Models;

/// <param name="MonthStarts">Payments that started a month, oldest first.</param>
public sealed record HomeFacts(MoneyFacts Money, IReadOnlyList<ExpenseDto> RecentExpenses, IReadOnlyList<DayTotal> Spending, IReadOnlyList<DateOnly> MonthStarts);
