using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetStocks;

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
