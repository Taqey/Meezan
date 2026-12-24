using Meezan.Application.Features.Stocks.Queries.GetAdminStock;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Stocks;

internal sealed class StockDetailRow
{
    public string Ticker { get; init; } = string.Empty;
    public string OfficialNameAr { get; init; } = string.Empty;
    public string? OfficialNameEn { get; init; }
    public string? DisplayName { get; init; }
    public string? DisplayNameEn { get; init; }
    public int? SectorId { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string? Logo { get; init; }
    public bool IsActive { get; init; }
    public decimal? Price { get; init; }
    public decimal? ChangePct { get; init; }
    public decimal? Open { get; init; }
    public decimal? High { get; init; }
    public decimal? Low { get; init; }
    public DateTime? PricedAt { get; init; }
    public string? PriceSource { get; init; }
    public decimal? Eps { get; init; }
    public decimal? Bvps { get; init; }
    public long? SharesOutstanding { get; init; }
    public decimal? NominalValue { get; init; }
    public decimal? EarningsGrowthPct { get; init; }
    public decimal? RevenueGrowthPct { get; init; }
    public DateOnly? NumbersOn { get; init; }

    public AdminStockDto ToDto() => new(
        Ticker, OfficialNameAr, OfficialNameEn, DisplayName, DisplayNameEn, SectorId, Currency, Logo, IsActive, Price, ChangePct, Open, High, Low, WireText.Utc(PricedAt), PriceSource,
        Eps, Bvps, SharesOutstanding, NominalValue, EarningsGrowthPct, RevenueGrowthPct, NumbersOn);
}
