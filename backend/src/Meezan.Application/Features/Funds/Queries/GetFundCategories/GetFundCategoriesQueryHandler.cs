using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Dtos;
using Meezan.Application.Features.Funds.Common.Helpers;

namespace Meezan.Application.Features.Funds.Queries.GetFundCategories;

public sealed class GetFundCategoriesQueryHandler(IFundReadService funds) : IRequestHandler<GetFundCategoriesQuery, ApiResponse<IReadOnlyList<FundCategoryDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FundCategoryDto>>> Handle(GetFundCategoriesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<FundCategoryDto>>.Success(FundTree.WithCounts(await funds.GetCategoriesAsync(cancellationToken), await funds.GetAllAsync(cancellationToken)), Messages.Done);
}
