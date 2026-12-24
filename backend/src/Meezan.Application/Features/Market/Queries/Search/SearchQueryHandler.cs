using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Helpers;
using Meezan.Application.Features.Stocks.Common.Helpers;

namespace Meezan.Application.Features.Market.Queries.Search;

public sealed class SearchQueryHandler(IStockReadService stocks, IFundReadService funds) : IRequestHandler<SearchQuery, ApiResponse<SearchDto>>
{
    public async Task<ApiResponse<SearchDto>> Handle(SearchQuery request, CancellationToken cancellationToken)
    {
        var text = SearchText.Normalize(request.Text ?? "");
        var foundStocks = (await stocks.GetAllAsync(cancellationToken)).Where(s => StockFilter.Matches(s, text))
            .OrderByDescending(s => s.Ticker.StartsWith(text, StringComparison.OrdinalIgnoreCase) || SearchText.Normalize(s.Name).StartsWith(text)).ThenByDescending(s => s.MarketCap ?? 0).ToList();
        var foundFunds = (await funds.GetAllAsync(cancellationToken)).Where(f => FundOrder.Matches(f, text))
            .OrderByDescending(f => f.Code.StartsWith(text, StringComparison.OrdinalIgnoreCase) || SearchText.Normalize(f.Name).StartsWith(text)).ThenBy(f => f.Name, SearchText.NameOrder).ToList();
        return ApiResponse<SearchDto>.Success(new([.. foundStocks.Take(5).Select(s => s.ToRow())], foundStocks.Count, [.. foundFunds.Take(5).Select(f => f.ToRow())], foundFunds.Count), Messages.Done);
    }
}
