using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class FundAnalysisResponse
{
    public FundScoresResponse? Scores { get; set; }
    public FundMetricsResponse? RawMetrics { get; set; }
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string? CalculatedAt { get; set; }
}
