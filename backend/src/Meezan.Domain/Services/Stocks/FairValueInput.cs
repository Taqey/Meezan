namespace Meezan.Domain.Services.Stocks;

public sealed record FairValueInput(decimal? Price, decimal? Pe, decimal? Peg, decimal? EarningsGrowthPct, decimal? Eps, decimal? Bvps, bool IsDollar);
