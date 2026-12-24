namespace Meezan.Application.Features.Users.Common.Models;

public sealed record ExportedExpense(DateOnly On, string Category, decimal Amount, string? Note);
