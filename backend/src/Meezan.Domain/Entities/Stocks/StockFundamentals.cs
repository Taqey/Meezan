namespace Meezan.Domain.Entities.Stocks;

public sealed class StockFundamentals
{
    public int StockId { get; set; }
    public decimal? Eps { get; set; }
    public decimal? Bvps { get; set; }
    public decimal? Pe { get; set; }
    public decimal? Pb { get; set; }
    public decimal? Peg { get; set; }
    public decimal? EarningsGrowthPct { get; set; }
    public decimal? RevenueGrowthPct { get; set; }
    public DateOnly? GrowthAsOf { get; set; }
    public string? GrowthSource { get; set; }
    public long? SharesOutstanding { get; set; }
    public decimal? NominalValue { get; set; }
    public DateOnly AsOf { get; set; }
    public required string Source { get; set; }
}
