namespace Meezan.Domain.Entities.Stocks;

public sealed class StockQuote
{
    public int StockId { get; set; }
    public decimal Price { get; set; }
    public decimal? ChangePct { get; set; }
    public decimal? Open { get; set; }
    public decimal? High { get; set; }
    public decimal? Low { get; set; }
    public decimal? MarketCap { get; set; }
    public DateTime AsOf { get; set; }
    public required string Source { get; set; }
}
