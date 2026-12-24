using System.Text.Json.Serialization;

namespace Meezan.Domain.Enums.Money;

/// <summary>The plan's buckets, and shares the user picked alone.</summary>
public enum AssetClass
{
    Core,
    Sat,
    Balanced,
    Fi,
    [JsonStringEnumMemberName("capital_preservation")] CapitalPreservation,
    Gold,
    Stocks
}
