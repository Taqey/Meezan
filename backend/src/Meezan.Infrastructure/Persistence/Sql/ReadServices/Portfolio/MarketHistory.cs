namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Portfolio;

internal sealed record MarketHistory(
    IReadOnlyDictionary<string, PricedStockRow> Quotes,
    IReadOnlyDictionary<string, IReadOnlyList<(DateOnly Day, double Price)>> Shares,
    IReadOnlyList<(DateOnly Day, double Price)> Index);
