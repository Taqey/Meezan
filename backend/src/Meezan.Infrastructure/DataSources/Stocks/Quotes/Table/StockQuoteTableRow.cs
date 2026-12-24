namespace Meezan.Infrastructure.DataSources.Stocks.Quotes.Table;

public record StockQuoteTableRow(
    string Symbol,
    string NameEn,
    string NameAr,
    string SectorName,
    decimal? Price,
    string? Currency,
    decimal? ChangePct,
    bool IsStale);
