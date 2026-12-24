namespace Meezan.Application.Features.Stocks.Common.Dtos;

/// <summary>Numbers typed by hand. A missing one stays as it is; ratios and fair value are computed from them.</summary>
public sealed record StockNumbersBody(
    decimal? Price = null, decimal? ChangePct = null, decimal? Open = null, decimal? High = null, decimal? Low = null,
    decimal? Eps = null, decimal? Bvps = null, long? SharesOutstanding = null, decimal? NominalValue = null, decimal? EarningsGrowthPct = null, decimal? RevenueGrowthPct = null);
