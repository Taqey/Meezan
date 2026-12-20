using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices.Market;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Scraping.DTOs;

namespace Meezan.Application.Features.Stocks.Queries.GetStock;

public class GetStockQueryHandler : IRequestHandler<GetStockQuery, ApiResponse<MarketDataDto>>
{
    private readonly IMarketDataReadService _readService;

    public GetStockQueryHandler(IMarketDataReadService readService)
    {
        _readService = readService;
    }

    public Task<ApiResponse<MarketDataDto>> Handle(GetStockQuery request, CancellationToken cancellationToken)
        => _readService.GetMarketDataAsync(request.Ticker, cancellationToken);
}
