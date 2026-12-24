using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Savings.Common.Dtos;

public sealed record SavingsDto(
    SavingsKind Kind,
    decimal Amount,
    long Id,
    bool CountsForEmergency,
    string? Place = null,
    DateOnly? MaturesOn = null);
