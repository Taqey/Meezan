namespace Meezan.Application.V1.Money.ReadServices;

public sealed record SpendingHistory(IReadOnlyList<DayTotal> Days, IReadOnlyList<DateOnly> MonthStarts);
