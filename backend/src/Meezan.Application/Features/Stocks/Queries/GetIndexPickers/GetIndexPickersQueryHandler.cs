using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.DTOs;

namespace Meezan.Application.Features.Stocks.Queries.GetIndexPickers;

public sealed class GetIndexPickersQueryHandler : IRequestHandler<GetIndexPickersQuery, ApiResponse<List<IndexPickerItemDto>>>
{
    private readonly IStockManagementReadQuery _readQuery;

    public GetIndexPickersQueryHandler(IStockManagementReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<List<IndexPickerItemDto>>> Handle(GetIndexPickersQuery request, CancellationToken cancellationToken)
    {
        var items = await _readQuery.GetAllIndicesAsync(cancellationToken);
        return ApiResponse<List<IndexPickerItemDto>>.Success(items);
    }
}
