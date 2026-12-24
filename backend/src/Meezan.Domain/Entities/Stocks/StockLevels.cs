namespace Meezan.Domain.Entities.Stocks;

/// <summary>Support and resistance around the pivot.</summary>
public sealed class StockLevels
{
    public int StockId { get; set; }
    public decimal S2 { get; set; }
    public decimal S1 { get; set; }
    public decimal Pivot { get; set; }
    public decimal R1 { get; set; }
    public decimal R2 { get; set; }
    public DateTime AsOf { get; set; }
}
