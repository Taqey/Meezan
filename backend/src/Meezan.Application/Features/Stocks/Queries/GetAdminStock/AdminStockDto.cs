namespace Meezan.Application.Features.Stocks.Queries.GetAdminStock;

public sealed record AdminStockDto(
    string Ticker, string OfficialNameAr, string? OfficialNameEn, string? DisplayName, string? DisplayNameEn, int? SectorId, string Currency, string? Logo, bool IsActive,
    decimal? Price, decimal? ChangePct, decimal? Open, decimal? High, decimal? Low, DateTime? PricedAt, string? PriceSource,
    decimal? Eps, decimal? Bvps, long? SharesOutstanding, decimal? NominalValue, decimal? EarningsGrowthPct, decimal? RevenueGrowthPct, DateOnly? NumbersOn);
