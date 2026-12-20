using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.DTOs;

namespace Meezan.Application.Features.Stocks.Queries.SearchStocks;

public sealed class SearchStocksQueryHandler : IRequestHandler<SearchStocksQuery, ApiResponse<List<StockManagementItemDto>>>
{
    private readonly IStockManagementReadQuery _readQuery;

    public SearchStocksQueryHandler(IStockManagementReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<List<StockManagementItemDto>>> Handle(SearchStocksQuery request, CancellationToken cancellationToken)
    {
        var items = await _readQuery.SearchStocksAsync(request.Query, cancellationToken);
        return ApiResponse<List<StockManagementItemDto>>.Success(items);
    }
}
