using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Portfolio.Common.Helpers;
using Meezan.Domain.Common;
using Meezan.Domain.Services.Portfolio;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Portfolio.Queries.RankStocks;

public sealed class RankStocksQueryHandler(IPortfolioReadService portfolio, IStockReadService stocks, IAssumptionReadService assumptions) : IRequestHandler<RankStocksQuery, ApiResponse<RankDto>>
{
    public async Task<ApiResponse<RankDto>> Handle(RankStocksQuery request, CancellationToken cancellationToken)
    {
        if (await portfolio.GetRiskAsync([.. request.Body.Tickers.Select(t => t.ToUpperInvariant()).Distinct()], cancellationToken) is not { } risk) return ApiResponse<RankDto>.Failure(Messages.MarketHistoryMissing, ErrorType.Unprocessable);

        var safeRate = (await assumptions.GetAsync(cancellationToken)).RiskFreeNet;
        var cards = (await stocks.GetAllAsync(cancellationToken)).ToDictionary(s => s.Ticker);
        var measured = risk.Stocks.ToDictionary(s => s.Ticker);
        var rows = StockRanking.Rank(risk.Stocks, YearlyRate.ToModel((double)safeRate / 100)).Select(x =>
        {
            var (stock, card) = (measured[x.Ticker], cards.GetValueOrDefault(x.Ticker));
            return new RankRowDto(x.Ticker, card?.Name ?? x.Ticker, Round(stock.ExpectedReturn * 100), Round(stock.Volatility * 100), Round(stock.Beta), Round(x.Reward), x.MarketPlace, card?.Logo);
        });
        return ApiResponse<RankDto>.Success(new([.. rows], Refusals.Of(risk, cards.ToDictionary(x => x.Key, x => x.Value.Name)), safeRate), Messages.Done);
    }

    private static decimal Round(double value) => (decimal)Rounding.Money(value);
}
