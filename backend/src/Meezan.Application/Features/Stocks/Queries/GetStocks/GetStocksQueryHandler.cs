using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Helpers;

namespace Meezan.Application.Features.Stocks.Queries.GetStocks;

public sealed class GetStocksQueryHandler(IStockReadService stocks) : IRequestHandler<GetStocksQuery, ApiResponse<PageDto<StockRowDto>>>
{
    public async Task<ApiResponse<PageDto<StockRowDto>>> Handle(GetStocksQuery request, CancellationToken cancellationToken)
    {
        var query = request.Query;
        var sort = query.Sort ?? StockSort.Name;
        var (page, size) = (query.Page ?? 1, query.PageSize ?? PageRules.MaxPageSize);
        var found = StockFilter.Apply(await stocks.GetAllAsync(cancellationToken), query).By(sort).ToList();
        return ApiResponse<PageDto<StockRowDto>>.Success(new([.. found.Skip((page - 1) * size).Take(size).Select(s => s.ToRow(sort))], page, size, found.Count), Messages.Done);
    }
}
