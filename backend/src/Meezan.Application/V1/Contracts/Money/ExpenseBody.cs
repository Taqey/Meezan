namespace Meezan.Application.V1.Contracts.Money;

public sealed record ExpenseBody(
    string ClientId,
    decimal Amount,
    int CategoryId,
    DateOnly On,
    string? Note = null);
