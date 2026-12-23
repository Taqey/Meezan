using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.V1.Assistant.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.ReadServices;
using Meezan.Application.V1.Portfolio.ReadServices;
using Meezan.Domain.Market.Rules;

namespace Meezan.Application.V1.Portfolio.Queries.OptimizePortfolio;

public sealed class OptimizePortfolioQueryHandler(IPortfolioReadService portfolio, IStockReadService stocks, IAssumptionReadService assumptions) : IRequestHandler<OptimizePortfolioQuery, ApiResponse<OptimizeDto>>
{
    public async Task<ApiResponse<OptimizeDto>> Handle(OptimizePortfolioQuery request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        var tickers = body.Tickers.Select(t => t.ToUpperInvariant()).Distinct().ToList();
        var risk = await portfolio.GetRiskAsync(tickers, cancellationToken);
        var safeRate = (await assumptions.GetAsync(cancellationToken)).RiskFreeNet;
        if (PortfolioOptimizer.Optimize(new(risk.Stocks, risk.MarketVariance, (double)safeRate / 100, body.Amount, (double)body.CapPercent)) is not { } best)
        {
            return ApiResponse<OptimizeDto>.Failure(Messages.OptimizeRule, ErrorType.Unprocessable);
        }

        var names = (await stocks.GetAllAsync(cancellationToken)).ToDictionary(s => s.Ticker, s => s.Name);
        return ApiResponse<OptimizeDto>.Success(new(
            best.Used,
            best.Cash,
            [.. best.Rows.Select(r => new OptimizeRowDto(r.Ticker, names.GetValueOrDefault(r.Ticker, r.Ticker), (decimal)r.Percent, r.Shares, r.Cost))],
            (decimal)best.Volatility,
            (decimal)best.Sharpe,
            best.Fallback,
            [.. tickers.Except(risk.Stocks.Select(s => s.Ticker))]), Messages.Done);
    }
}
