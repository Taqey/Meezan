using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetStock;

public sealed class GetStockQueryHandler(IStockReadService stocks, ICurrentUser currentUser) : IRequestHandler<GetStockQuery, ApiResponse<StockDetailDto>>
{
    public async Task<ApiResponse<StockDetailDto>> Handle(GetStockQuery request, CancellationToken cancellationToken)
    {
        if (await stocks.GetAsync(request.Ticker, cancellationToken) is not { } stock) return ApiResponse<StockDetailDto>.NotFound(Messages.StockUnknown);
        if (currentUser.UserId is not { } userId) return ApiResponse<StockDetailDto>.Success(stock, Messages.Done);

        var marks = await stocks.GetMarksAsync(userId, stock.Ticker, cancellationToken);
        return ApiResponse<StockDetailDto>.Success(stock with { IsFavourite = marks.IsFavourite, IsPicked = marks.IsPicked }, Messages.Done);
    }
}
