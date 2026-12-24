namespace Meezan.Application.Features.Stocks.Commands.ImportGrowth;

public sealed record GrowthRowBody(string Ticker, decimal? EarningsGrowthPct, decimal? RevenueGrowthPct);
