using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Queries.GetStockDataStatuses;

public sealed class GetStockDataStatusesQueryHandler
    : IRequestHandler<GetStockDataStatusesQuery, ApiResponse<PaginationDto<StockDataStatusItem>>>
{
    private readonly IMarketDataAdminService _service;

    public GetStockDataStatusesQueryHandler(IMarketDataAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<PaginationDto<StockDataStatusItem>>> Handle(
        GetStockDataStatusesQuery request,
        CancellationToken cancellationToken)
    {
        var items = (await _service.GetAllDataStatusesAsync(cancellationToken)).ToList();
        return ApiResponse<PaginationDto<StockDataStatusItem>>.Success(new PaginationDto<StockDataStatusItem>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        });
    }
}
