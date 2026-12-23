namespace Meezan.Application.V1.Contracts.Admin;

public sealed record GrowthRowBody(string Ticker, decimal? EarningsGrowthPct, decimal? RevenueGrowthPct);
