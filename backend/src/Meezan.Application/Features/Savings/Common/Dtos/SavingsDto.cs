using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Savings.Common.Dtos;

public sealed record SavingsDto(
    SavingsKind Kind,
    decimal Amount,
    long Id,
    string? Place = null,
    DateOnly? MaturesOn = null,
    decimal? Grams = null,
    int? Karat = null,
    bool? IsForWearing = null);
