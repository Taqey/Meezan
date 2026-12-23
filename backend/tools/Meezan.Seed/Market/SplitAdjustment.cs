namespace Meezan.Seed.Market;

/// <param name="Day">First day at the new level.</param>
/// <param name="Ratio">New price ÷ old price. Every earlier price was multiplied by it.</param>
public sealed record SplitAdjustment(DateOnly Day, decimal Before, decimal After, decimal Ratio);
