namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class RatesRow
{
    public string Ticker { get; init; } = string.Empty;
    public decimal? MusaffaRatePct { get; init; }
    public decimal? SpRatePct { get; init; }
    public decimal? AaoifiIncomePerShare { get; init; }
    public decimal? FaisalRatePct { get; init; }
}
