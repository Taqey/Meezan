namespace Meezan.Domain.Services.Commitments;

/// <param name="MonthEnd">The first day of the user's next month.</param>
public sealed record MonthTasksInput(DateOnly Today, DateOnly MonthEnd, IReadOnlyList<MonthTaskInput> Items);
