using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Money;

public sealed record SavingsDto(
    SavingsKind Kind,
    decimal Amount,
    long Id,
    bool CountsForEmergency,
    string? Place = null,
    DateOnly? MaturesOn = null);
