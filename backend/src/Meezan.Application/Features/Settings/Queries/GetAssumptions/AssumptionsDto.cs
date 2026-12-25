using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Settings.Queries.GetAssumptions;

public sealed record AssumptionsDto(
    decimal Inflation,
    decimal ReferenceRate,
    IReadOnlyDictionary<AssetClass, decimal> Returns,
    IReadOnlyDictionary<string, RateDto> Rates,
    decimal? Gold21 = null,
    decimal? Gold24 = null,
    DateOnly? GoldOn = null,
    string? GoldSource = null);
