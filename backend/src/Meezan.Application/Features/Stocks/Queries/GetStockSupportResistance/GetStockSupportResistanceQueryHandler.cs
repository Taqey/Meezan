using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Scraping.DTOs;

namespace Meezan.Application.Features.Stocks.Queries.GetStockSupportResistance;

public class GetStockSupportResistanceQueryHandler
    : IRequestHandler<GetStockSupportResistanceQuery, ApiResponse<SupportResistanceDto>>
{
    private readonly IStockRepository _stockRepo;
    private readonly IStockSupportResistanceRepository _srRepo;

    public GetStockSupportResistanceQueryHandler(
        IStockRepository stockRepo,
        IStockSupportResistanceRepository srRepo)
    {
        _stockRepo = stockRepo;
        _srRepo = srRepo;
    }

    public async Task<ApiResponse<SupportResistanceDto>> Handle(
        GetStockSupportResistanceQuery request,
        CancellationToken cancellationToken)
    {
        var stock = await _stockRepo.GetByTickerAsync(request.Ticker.ToUpperInvariant(), cancellationToken);
        if (stock is null) return ApiResponse<SupportResistanceDto>.NotFound("Stock not found.");

        var sr = await _srRepo.GetByStockIdAsync(stock.Id, cancellationToken);
        if (sr is null) return ApiResponse<SupportResistanceDto>.NotFound("Support and resistance levels not found.");

        return ApiResponse<SupportResistanceDto>.Success(new SupportResistanceDto(
            Ticker: stock.Ticker,
            NameAr: stock.NameAr,
            NameEn: stock.NameEn,
            LastPrice: sr.LastPrice,
            ChangePct: sr.ChangePct,
            Pivot: sr.Pivot,
            R1: sr.R1,
            R2: sr.R2,
            S1: sr.S1,
            S2: sr.S2,
            FetchedAt: sr.FetchedAt
        ));
    }
}
