using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Money;

public sealed record SavingsBody(
    SavingsKind Kind,
    decimal Amount,
    string? Place = null,
    DateOnly? MaturesOn = null);
