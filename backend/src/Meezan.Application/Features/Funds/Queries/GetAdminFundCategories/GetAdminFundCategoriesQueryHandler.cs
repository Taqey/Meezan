using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Funds.Queries.GetAdminFundCategories;

public sealed class GetAdminFundCategoriesQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetAdminFundCategoriesQuery, ApiResponse<IReadOnlyList<AdminFundCategoryDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminFundCategoryDto>>> Handle(GetAdminFundCategoriesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminFundCategoryDto>>.Success(await funds.GetCategoriesAsync(cancellationToken), Messages.Done);
}
