using Meezan.Application.V1.Contracts.Money;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Money.ReadServices;

/// <param name="MonthStarts">Payments that started a month, oldest first.</param>
public sealed record HomeFacts(MoneyFacts Money, IReadOnlyList<ExpenseDto> RecentExpenses, IReadOnlyList<DayTotal> Spending, IReadOnlyList<DateOnly> MonthStarts);
