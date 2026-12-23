namespace Meezan.Application.V1.Contracts.Money;

public sealed record UsualExpenseDto(
    int CategoryId,
    decimal LastAmount);
