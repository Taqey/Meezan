using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Stocks.Common.Models;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStocks;

public sealed class GetAdminStocksQueryHandler(IStockAdminReadService stocks, TimeProvider time) : IRequestHandler<GetAdminStocksQuery, ApiResponse<PageDto<AdminStockRowDto>>>
{
    /// <summary>Longer than any holiday of the exchange.</summary>
    private const int StaleAfterDays = 14;

    public async Task<ApiResponse<PageDto<AdminStockRowDto>>> Handle(GetAdminStocksQuery request, CancellationToken cancellationToken)
    {
        var filter = new AdminStockFilter(request.Q?.Trim(), request.State, request.SectorId, request.Page, request.PageSize);
        return ApiResponse<PageDto<AdminStockRowDto>>.Success(await stocks.GetStocksAsync(filter, time.UtcNow().AddDays(-StaleAfterDays), cancellationToken), Messages.Done);
    }
}
