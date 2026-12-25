using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Common.Models;

/// <summary>The numbers the calculations start from, all in percent a year.</summary>
public sealed record AssumptionSet(
    decimal Inflation,
    decimal ReferenceRate,
    decimal RiskFreeNet,
    IReadOnlyDictionary<AssetClass, decimal> Returns,
    IReadOnlyDictionary<string, DatedRate> Dated,
    decimal? Gold21,
    decimal? Gold24,
    DateOnly? GoldOn,
    string? GoldSource,
    decimal? GoldBuy21 = null,
    DateTime? GoldAt = null);
