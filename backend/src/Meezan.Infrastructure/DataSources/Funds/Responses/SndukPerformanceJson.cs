namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class SndukPerformanceJson
{
    public SndukPricePointDto[] Data { get; set; } = [];
    public SndukPerformanceSummaryDto? Summary { get; set; }
}
