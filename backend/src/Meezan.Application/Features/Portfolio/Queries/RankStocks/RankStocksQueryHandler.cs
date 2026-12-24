using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Portfolio.Common.Helpers;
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
        var rows = RankRows.Of(StockRanking.Rank(risk.Stocks, YearlyRate.ToModel((double)safeRate / 100)), risk.Stocks, cards);
        return ApiResponse<RankDto>.Success(new(rows, Refusals.Of(risk, cards.ToDictionary(x => x.Key, x => x.Value.Name)), safeRate), Messages.Done);
    }
}
