using Meezan.Domain.Enums.Assistant;
using System.Text.Json.Serialization;

namespace Meezan.Domain.Services.Assistant;

/// <summary>The 13 answers, under the keys the app sends.</summary>
/// <param name="Horizon">1 under 2 years, 2 two to three, 4 three to five, 7 longer.</param>
/// <param name="Loss">The situations s1 to s7 are worth 0, 5 or 10 each.</param>
public sealed record AssessmentAnswers(
    [property: JsonPropertyName("g")] string Goal,
    [property: JsonPropertyName("n")] CashNeed NeedWithinYear,
    [property: JsonPropertyName("h")] int Horizon,
    [property: JsonPropertyName("s1")] int Loss,
    [property: JsonPropertyName("s2")] int ReturnPath,
    [property: JsonPropertyName("s3")] int Experience,
    [property: JsonPropertyName("s4")] int Checking,
    [property: JsonPropertyName("s5")] int LongFall,
    [property: JsonPropertyName("s6")] int Priority,
    [property: JsonPropertyName("s7")] int MoreEquity,
    [property: JsonPropertyName("gd")] GoldChoice Gold,
    [property: JsonPropertyName("sh")] InvestmentUniverse Universe,
    [property: JsonPropertyName("tm")] FollowUp FollowUp)
{
    /// <summary>Willingness to take risk, 0 to 100.</summary>
    [JsonIgnore]
    public double Tolerance => (Loss + ReturnPath + Experience + Checking + LongFall + Priority + MoreEquity) / 70d * 100;

    [JsonIgnore]
    public bool NeedsMoneySoon => NeedWithinYear != CashNeed.No || Horizon < 2;
}
