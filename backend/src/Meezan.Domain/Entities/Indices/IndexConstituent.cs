namespace Meezan.Domain.Entities.Indices;

public sealed class IndexConstituent
{
    public int IndexId { get; set; }
    public int StockId { get; set; }
    public decimal? WeightPct { get; set; }
}
