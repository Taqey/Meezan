namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class FundScoresResponse
{
    public decimal? Performance { get; set; }
    public decimal? Risk { get; set; }
    public decimal? Cost { get; set; }
    public decimal? Stability { get; set; }
    public decimal? Diversification { get; set; }
    public decimal? Total { get; set; }
}
