using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Portfolio.Common.Helpers;
using Meezan.Domain.Services.Portfolio;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Portfolio.Queries.OptimizePortfolio;

public sealed class OptimizePortfolioQueryHandler(IPortfolioReadService portfolio, IStockReadService stocks, IAssumptionReadService assumptions) : IRequestHandler<OptimizePortfolioQuery, ApiResponse<OptimizeDto>>
{
    public async Task<ApiResponse<OptimizeDto>> Handle(OptimizePortfolioQuery request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        if (await portfolio.GetRiskAsync([.. body.Tickers.Select(t => t.ToUpperInvariant()).Distinct()], cancellationToken) is not { } risk) return ApiResponse<OptimizeDto>.Failure(Messages.MarketHistoryMissing, ErrorType.Unprocessable);

        var safeRate = (await assumptions.GetAsync(cancellationToken)).RiskFreeNet;
        var input = new PortfolioInput(risk.Stocks, risk.MarketVariance, YearlyRate.ToModel((double)safeRate / 100), body.Amount, (double)body.CapPercent, risk.Correlation);
        if (PortfolioOptimizer.Optimize(input) is not { } single || PortfolioOptimizer.Optimize(input with { Model = PortfolioModel.ConstantCorrelation }) is not { } together)
        {
            return ApiResponse<OptimizeDto>.Failure(Messages.OptimizeRule, ErrorType.Unprocessable);
        }

        var names = (await stocks.GetAllAsync(cancellationToken)).ToDictionary(s => s.Ticker, s => s.Name);
        var (first, second) = (OptimizeModels.ToDto(single, names), OptimizeModels.ToDto(together, names));
        return ApiResponse<OptimizeDto>.Success(new(first.Used, first.Cash, first.Rows, first.ExpectedReturn, first.Volatility, first.Sharpe, first.Fallback, [.. risk.Refused.Keys], second, Refusals.Of(risk, names), safeRate), Messages.Done);
    }
}
