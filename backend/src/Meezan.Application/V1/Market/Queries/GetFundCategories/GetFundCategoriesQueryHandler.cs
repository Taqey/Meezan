using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetFundCategories;

public sealed class GetFundCategoriesQueryHandler(IFundReadService funds) : IRequestHandler<GetFundCategoriesQuery, ApiResponse<IReadOnlyList<FundCategoryDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FundCategoryDto>>> Handle(GetFundCategoriesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<FundCategoryDto>>.Success(FundTree.WithCounts(await funds.GetCategoriesAsync(cancellationToken), await funds.GetAllAsync(cancellationToken)), Messages.Done);
}
