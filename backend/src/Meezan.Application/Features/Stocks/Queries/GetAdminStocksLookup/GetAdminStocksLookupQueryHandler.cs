using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStocksLookup;

public sealed class GetAdminStocksLookupQueryHandler
    : IRequestHandler<GetAdminStocksLookupQuery, ApiResponse<PaginationDto<AdminStockLookupItem>>>
{
    private readonly IMarketDataAdminService _service;

    public GetAdminStocksLookupQueryHandler(IMarketDataAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<PaginationDto<AdminStockLookupItem>>> Handle(
        GetAdminStocksLookupQuery request,
        CancellationToken cancellationToken)
    {
        var items = (await _service.GetAllStocksForLookupAsync(cancellationToken)).ToList();
        return ApiResponse<PaginationDto<AdminStockLookupItem>>.Success(new PaginationDto<AdminStockLookupItem>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        });
    }
}
