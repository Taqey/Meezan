namespace Meezan.Application.Features.Expenses.Common.Models;

/// <param name="CategoryId">A group also brings its items.</param>
public sealed record ExpenseFilter(DateOnly? From, DateOnly? To, int? CategoryId, int Page, int PageSize);
