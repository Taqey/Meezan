namespace Meezan.Seed.Market;

/// <param name="Day">First day at the new level.</param>
/// <param name="Ratio">New price ÷ old price. Every earlier price was multiplied by it.</param>
public sealed record SplitAdjustment(DateOnly Day, decimal Before, decimal After, decimal Ratio)
{
    /// <summary>A split or a bonus issue lowers the price. A rise past the daily limit has another cause, so a person should check it.</summary>
    public bool NeedsReview => Ratio > 1;
}
