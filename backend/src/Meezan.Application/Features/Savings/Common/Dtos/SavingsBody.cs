using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Savings.Common.Dtos;

/// <param name="Amount">Worked out by the server when <paramref name="Grams"/> is sent.</param>
/// <param name="Grams">Gold by weight, always with <paramref name="Karat"/>.</param>
/// <param name="IsForWearing">Jewellery that is worn: left out of zakat.</param>
public sealed record SavingsBody(
    SavingsKind Kind,
    decimal Amount,
    string? Place = null,
    DateOnly? MaturesOn = null,
    decimal? Grams = null,
    int? Karat = null,
    bool? IsForWearing = null);
