namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Portfolio;

internal sealed class PricedStockRow
{
    public string Ticker { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Currency { get; init; } = string.Empty;
}
