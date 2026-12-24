namespace Meezan.Application.Features.Expenses.Common.Models;

public sealed record SpendingHistory(IReadOnlyList<DayTotal> Days, IReadOnlyList<DateOnly> MonthStarts);
