namespace Meezan.Application.Features.Expenses.Queries.GetUsualExpenses;

public sealed record UsualExpenseDto(
    int CategoryId,
    decimal AverageAmount);
