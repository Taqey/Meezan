namespace Meezan.Domain.Market;

public sealed class FundPerformance
{
    public int FundId { get; set; }
    public decimal Price { get; set; }
    public decimal? ChangePct { get; set; }
    public decimal? Return1M { get; set; }
    public decimal? Return3M { get; set; }
    public decimal? Return6M { get; set; }
    public decimal? Return1Y { get; set; }
    public decimal? Return3Y { get; set; }
    public decimal? Volatility { get; set; }
    public decimal? MaxDrawdown { get; set; }
    public decimal? Consistency { get; set; }
    public decimal? Score { get; set; }
    public decimal? Size { get; set; }
    public DateOnly PriceOn { get; set; }
    public DateTime UpdatedAt { get; set; }
}
