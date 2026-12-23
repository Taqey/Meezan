namespace Meezan.Application.V1.Contracts.Money;

public sealed record ExpenseDto(
    long Id,
    string ClientId,
    decimal Amount,
    int CategoryId,
    DateOnly On,
    string? Note = null);
