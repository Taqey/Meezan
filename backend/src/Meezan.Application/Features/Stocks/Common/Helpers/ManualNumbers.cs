using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Stocks.Common.Helpers;

/// <summary>Writes numbers typed in the admin and computes what follows from them.</summary>
public static class ManualNumbers
{
    public const string Source = "Admin";

    public static void Apply(Stock stock, StockNumbersBody body, DateOnly today, DateTime now)
    {
        if (body.Price is { } price) ApplyPrice(stock, price, body, now);
        if (HasAccounts(body)) ApplyAccounts(stock, body, today);
        StockNumbers.Revalue(stock, now);
        if (body.Price is not null) StockNumbers.UpdateLevels(stock);
    }

    private static void ApplyPrice(Stock stock, decimal price, StockNumbersBody body, DateTime now)
    {
        stock.Quote ??= new StockQuote { Source = Source };
        (stock.Quote.Price, stock.Quote.ChangePct, stock.Quote.AsOf, stock.Quote.Source) = (price, body.ChangePct, now, Source);
        (stock.Quote.Open, stock.Quote.High, stock.Quote.Low) = (body.Open, body.High, body.Low);
    }

    private static void ApplyAccounts(Stock stock, StockNumbersBody body, DateOnly today)
    {
        var numbers = stock.Fundamentals ??= new StockFundamentals { Source = Source };
        (numbers.Eps, numbers.Bvps) = (body.Eps ?? numbers.Eps, body.Bvps ?? numbers.Bvps);
        (numbers.SharesOutstanding, numbers.NominalValue) = (body.SharesOutstanding ?? numbers.SharesOutstanding, body.NominalValue ?? numbers.NominalValue);
        (numbers.Source, numbers.AsOf) = (Source, today);
        if (body.EarningsGrowthPct is null && body.RevenueGrowthPct is null) return;
        (numbers.EarningsGrowthPct, numbers.RevenueGrowthPct) = (body.EarningsGrowthPct ?? numbers.EarningsGrowthPct, body.RevenueGrowthPct ?? numbers.RevenueGrowthPct);
        (numbers.GrowthAsOf, numbers.GrowthSource) = (today, Source);
    }

    private static bool HasAccounts(StockNumbersBody body) =>
        body.Eps is not null || body.Bvps is not null || body.SharesOutstanding is not null || body.NominalValue is not null || body.EarningsGrowthPct is not null || body.RevenueGrowthPct is not null;
}
