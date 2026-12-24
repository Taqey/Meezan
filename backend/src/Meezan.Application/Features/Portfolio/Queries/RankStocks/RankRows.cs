using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Domain.Common;
using Meezan.Domain.Services.Portfolio;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Portfolio.Queries.RankStocks;

internal static class RankRows
{
    public static IReadOnlyList<RankRowDto> Of(IEnumerable<StockRank> ranks, IEnumerable<StockRisk> stocks, IReadOnlyDictionary<string, StockCard> cards)
    {
        var measured = stocks.ToDictionary(s => s.Ticker);
        return [.. ranks.Select(x => ToRow(x, measured[x.Ticker], cards.GetValueOrDefault(x.Ticker)))];
    }

    private static RankRowDto ToRow(StockRank rank, StockRisk stock, StockCard? card) => new(
        rank.Ticker,
        card?.Name ?? rank.Ticker,
        Round(stock.ExpectedReturn * 100),
        Round(stock.Volatility * 100),
        Round(stock.Beta),
        Round(rank.Reward),
        rank.MarketPlace,
        card?.Logo);

    private static decimal Round(double value) => (decimal)Rounding.Money(value);
}
