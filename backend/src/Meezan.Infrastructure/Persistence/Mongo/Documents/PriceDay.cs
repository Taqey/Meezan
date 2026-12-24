namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>Short names on purpose: they repeat hundreds of times in every document.</summary>
public sealed class PriceDay
{
    /// <summary>Day of the year, from 1.</summary>
    public int D { get; init; }

    /// <summary>Price.</summary>
    public double V { get; init; }
}
