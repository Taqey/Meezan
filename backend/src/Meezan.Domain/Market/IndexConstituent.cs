namespace Meezan.Domain.Market;

public sealed class IndexConstituent
{
    public int IndexId { get; set; }
    public int StockId { get; set; }
    public decimal? WeightPct { get; set; }
}
