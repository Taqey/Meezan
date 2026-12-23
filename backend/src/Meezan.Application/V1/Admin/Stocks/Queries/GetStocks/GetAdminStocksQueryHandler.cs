using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Stocks.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Stocks.Queries.GetStocks;

public sealed class GetAdminStocksQueryHandler(IStockAdminReadService stocks, TimeProvider time) : IRequestHandler<GetAdminStocksQuery, ApiResponse<PageDto<AdminStockRowDto>>>
{
    /// <summary>Longer than any holiday of the exchange.</summary>
    private const int StaleAfterDays = 14;

    public async Task<ApiResponse<PageDto<AdminStockRowDto>>> Handle(GetAdminStocksQuery request, CancellationToken cancellationToken)
    {
        var filter = new StockFilter(request.Q?.Trim(), request.State, request.SectorId, request.Page, request.PageSize);
        return ApiResponse<PageDto<AdminStockRowDto>>.Success(await stocks.GetStocksAsync(filter, time.UtcNow().AddDays(-StaleAfterDays), cancellationToken), Messages.Done);
    }
}
