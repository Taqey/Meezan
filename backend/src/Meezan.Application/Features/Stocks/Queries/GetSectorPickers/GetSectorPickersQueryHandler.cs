using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.DTOs;

namespace Meezan.Application.Features.Stocks.Queries.GetSectorPickers;

public sealed class GetSectorPickersQueryHandler : IRequestHandler<GetSectorPickersQuery, ApiResponse<List<SectorPickerItemDto>>>
{
    private readonly IStockManagementReadQuery _readQuery;

    public GetSectorPickersQueryHandler(IStockManagementReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<List<SectorPickerItemDto>>> Handle(GetSectorPickersQuery request, CancellationToken cancellationToken)
    {
        var items = await _readQuery.GetAllSectorsAsync(cancellationToken);
        return ApiResponse<List<SectorPickerItemDto>>.Success(items);
    }
}
