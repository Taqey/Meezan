namespace Meezan.Application.Common.Interfaces.NoSql;

public sealed record NoSqlStockSnapshot(
    string Ticker,
    decimal? Price,
    decimal? PeRatio,
    decimal? PegRatio,
    decimal? EarningsGrowthPct,
    decimal? RevenueGrowthPct,
    DateTime UpdatedAtUtc);
