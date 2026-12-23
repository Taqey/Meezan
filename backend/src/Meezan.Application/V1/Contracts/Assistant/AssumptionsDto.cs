using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record AssumptionsDto(
    decimal Inflation,
    decimal ReferenceRate,
    IReadOnlyDictionary<AssetClass, decimal> Returns,
    decimal? Gold21 = null,
    decimal? Gold24 = null,
    DateOnly? GoldOn = null,
    string? GoldSource = null);
