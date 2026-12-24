using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Shariah;

namespace Meezan.Application.Features.Stocks.Queries.GetStock;

/// <param name="HasBoard">The company has its own Shariah board, so there is no report to open.</param>
/// <param name="Dividends">Cash dividends we know of, newest first, coming ones included. Nothing is known about a share without them.</param>
public sealed record StockDetailDto(
    string Ticker,
    string Name,
    bool IsFinancial,
    IReadOnlyList<string> Indices,
    IReadOnlyList<FairValueDto> Fair,
    ShariahState Shariah,
    IReadOnlyList<ChartRange> ChartRanges,
    string? Logo = null,
    string? Sector = null,
    int? SectorId = null,
    decimal? Price = null,
    decimal? ChangePct = null,
    decimal? Open = null,
    decimal? High = null,
    decimal? Low = null,
    decimal? Pe = null,
    decimal? Peg = null,
    decimal? Pb = null,
    decimal? Eps = null,
    decimal? Bvps = null,
    decimal? EarningsGrowth = null,
    decimal? RevenueGrowth = null,
    decimal? MarketCap = null,
    LevelsDto? Levels = null,
    DateOnly? GrowthAsOf = null,
    bool? IsFavourite = null,
    bool? IsPicked = null,
    bool? HasBoard = null,
    IReadOnlyList<StockDividendDto>? Dividends = null);
