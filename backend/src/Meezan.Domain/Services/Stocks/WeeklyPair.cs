namespace Meezan.Domain.Services.Stocks;

/// <summary>What a share and the index did between the same two days.</summary>
/// <param name="Week">Counts weeks from Sunday, as the exchange opens.</param>
public readonly record struct WeeklyPair(int Week, double Own, double Market);
