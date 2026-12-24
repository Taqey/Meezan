using Meezan.Domain.Enums.Stocks;

namespace Meezan.Domain.Entities.Stocks;

/// <summary>Both fair values, and the one shown: PEG when there is one, Graham otherwise.</summary>
public sealed class StockValuation
{
    public int StockId { get; set; }
    public decimal? PegValue { get; set; }
    public decimal? GrahamValue { get; set; }
    public FairMethod? Method { get; set; }
    public decimal? Value { get; set; }

    /// <summary>(price ÷ fair value − 1) × 100. Negative means the price is below fair value.</summary>
    public decimal? GapPct { get; set; }
    public DateTime ComputedAt { get; set; }
}
