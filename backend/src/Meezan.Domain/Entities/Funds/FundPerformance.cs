using Meezan.Domain.Enums.Funds;

namespace Meezan.Domain.Entities.Funds;

public sealed class FundPerformance
{
    public int FundId { get; set; }
    public decimal Price { get; set; }
    public decimal? ChangePct { get; set; }
    public decimal? Return1Y { get; set; }
    public ReturnSource? Return1YSource { get; set; }

    /// <summary>Cumulative, not per year.</summary>
    public decimal? Return3Y { get; set; }
    public ReturnSource? Return3YSource { get; set; }
    public decimal? Volatility { get; set; }
    public decimal? MaxDrawdown { get; set; }
    public decimal? Consistency { get; set; }
    /// <summary>FairScore.</summary>
    public decimal? Score { get; set; }
    public decimal? Size { get; set; }
    public DateOnly PriceOn { get; set; }
    public DateTime UpdatedAt { get; set; }
}
