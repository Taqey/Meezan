using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetFunds;

public sealed class GetFundsQueryHandler(IFundReadService funds) : IRequestHandler<GetFundsQuery, ApiResponse<PageDto<FundRowDto>>>
{
    public async Task<ApiResponse<PageDto<FundRowDto>>> Handle(GetFundsQuery request, CancellationToken cancellationToken)
    {
        var query = request.Query;
        var sort = query.Sort ?? FundSort.Return1Y;
        var (page, size) = (query.Page ?? 1, query.PageSize ?? PageRules.MaxPageSize);
        var text = SearchText.Normalize(query.Q ?? "");
        var slugs = query.Category is null ? null : FundTree.Under(query.Category, await funds.GetCategoriesAsync(cancellationToken));
        var found = (await funds.GetAllAsync(cancellationToken))
            .Where(f => (slugs is null || slugs.Contains(f.Category)) && (query.Shariah is null || f.IsShariah == query.Shariah) && (text.Length == 0 || FundOrder.Matches(f, text)))
            .By(sort).ToList();
        return ApiResponse<PageDto<FundRowDto>>.Success(new([.. found.Skip((page - 1) * size).Take(size).Select(f => f.ToRow(sort))], page, size, found.Count), Messages.Done);
    }
}
