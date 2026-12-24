using System.Text.Json.Serialization;

namespace Meezan.Domain.Enums.Assistant;

public enum InvestmentUniverse { [JsonStringEnumMemberName("sh")] Shariah, All }
