namespace Meezan.Application.Features.Expenses.Common.Dtos;

public sealed record ExpenseDto(
    long Id,
    string ClientId,
    decimal Amount,
    int CategoryId,
    DateOnly On,
    string? Note = null);
