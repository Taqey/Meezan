using Meezan.Application.Features.Expenses.Common.Dtos;

namespace Meezan.Application.Features.Expenses.Commands.AddExpenses;

public sealed record BulkExpensesBody(
    IReadOnlyList<ExpenseBody> Expenses);
