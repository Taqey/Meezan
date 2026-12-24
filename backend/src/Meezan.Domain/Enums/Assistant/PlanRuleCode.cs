using System.Text.Json.Serialization;

namespace Meezan.Domain.Enums.Assistant;

public enum PlanRuleCode
{
    ShortHorizon,
    SmallAmount,
    Age50,
    Age60,
    [JsonStringEnumMemberName("100MinusAge")] HundredMinusAge,
    Vanguard40,
    Fifty,
    [JsonStringEnumMemberName("110MinusAge")] HundredTenMinusAge,
    Vanguard60,
    [JsonStringEnumMemberName("120MinusAge")] HundredTwentyMinusAge,
    Vanguard80,
    Buffett90
}
