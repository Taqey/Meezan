namespace Meezan.Application.V1.Contracts.Money;

public sealed record BulkExpensesBody(
    IReadOnlyList<ExpenseBody> Expenses);
