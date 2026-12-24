using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Savings.Common.Dtos;

public sealed record SavingsBody(
    SavingsKind Kind,
    decimal Amount,
    string? Place = null,
    DateOnly? MaturesOn = null);
