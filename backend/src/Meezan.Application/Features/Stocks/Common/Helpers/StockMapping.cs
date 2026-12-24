using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Stocks.Common.Helpers;

public static class StockMapping
{
    public static void Apply(this SaveStockBody body, Stock stock)
    {
        (stock.OfficialNameAr, stock.OfficialNameEn) = (body.OfficialNameAr.Trim(), Clean(body.OfficialNameEn));
        (stock.DisplayName, stock.DisplayNameEn) = (Clean(body.DisplayName), Clean(body.DisplayNameEn));
        (stock.SectorId, stock.Currency, stock.Logo) = (body.SectorId, body.Currency, Clean(body.Logo));
    }

    public static SaveStockBody ToBody(this Stock stock) =>
        new(stock.OfficialNameAr, stock.OfficialNameEn, stock.DisplayName, stock.DisplayNameEn, stock.SectorId, stock.Currency, stock.Logo);

    public static StockNumbersBody ToNumbers(this Stock stock) => new(
        stock.Quote?.Price, stock.Quote?.ChangePct, stock.Quote?.Open, stock.Quote?.High, stock.Quote?.Low, stock.Fundamentals?.Eps, stock.Fundamentals?.Bvps,
        stock.Fundamentals?.SharesOutstanding, stock.Fundamentals?.NominalValue, stock.Fundamentals?.EarningsGrowthPct, stock.Fundamentals?.RevenueGrowthPct);

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
