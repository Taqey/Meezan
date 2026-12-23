using System.Text.Json.Serialization;

namespace Meezan.Domain.Assistant.Rules;

public enum InvestmentUniverse { [JsonStringEnumMemberName("sh")] Shariah, All }
