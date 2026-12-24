using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Funds.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetAdminFundCategories;

public sealed class GetAdminFundCategoriesQueryHandler(IFundAdminReadService funds) : IRequestHandler<GetAdminFundCategoriesQuery, ApiResponse<IReadOnlyList<AdminFundCategoryDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AdminFundCategoryDto>>> Handle(GetAdminFundCategoriesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AdminFundCategoryDto>>.Success(await funds.GetCategoriesAsync(cancellationToken), Messages.Done);
}
