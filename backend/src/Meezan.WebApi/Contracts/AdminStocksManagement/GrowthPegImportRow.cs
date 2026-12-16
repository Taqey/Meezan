namespace Meezan.WebApi.Contracts.AdminStocksManagement;

public sealed record GrowthPegImportRow(
    string Ticker,
    decimal? EarningsGrowthRate,
    decimal? EpsGrowthRate,
    decimal? PegRatio);
