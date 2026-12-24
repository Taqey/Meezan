namespace Meezan.Domain.Enums.Funds;

/// <summary>Where a fund's return comes from.</summary>
public enum ReturnSource
{
    /// <summary>Our own daily prices, by the same rule as the chart.</summary>
    History,

    /// <summary>The number the source publishes, kept only while our prices are too few.</summary>
    Provider
}
