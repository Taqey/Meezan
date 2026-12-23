using Meezan.Domain.Market;

namespace Meezan.Application.V1.Contracts.Market;

/// <summary>metric is present only for sorts other than name, rise and fall.</summary>
public sealed record StockRowDto(
    string Ticker,
    string Name,
    string? Logo = null,
    decimal? Price = null,
    decimal? ChangePct = null,
    decimal? Metric = null,
    FairMethod? FairMethod = null);
