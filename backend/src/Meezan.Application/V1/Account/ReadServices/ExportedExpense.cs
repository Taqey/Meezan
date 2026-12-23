namespace Meezan.Application.V1.Account.ReadServices;

public sealed record ExportedExpense(DateOnly On, string Category, decimal Amount, string? Note);
