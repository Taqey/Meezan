using Meezan.Domain.Enums.Funds;

namespace Meezan.Domain.Entities.Funds;

public sealed class FundPerformance
{
    public int FundId { get; set; }
    public decimal Price { get; set; }
    public decimal? ChangePct { get; set; }
    /// <summary>This year so far, or from the first price when that is later. This and the two below come from our own prices only.</summary>
    public decimal? ReturnYtd { get; set; }
    public decimal? Return3M { get; set; }
    public decimal? Return6M { get; set; }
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
