using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.ReadServices;

namespace Meezan.Application.V1.Money.Queries.GetCategories;

public sealed class GetCategoriesQueryHandler(IMoneyReadService money) : IRequestHandler<GetCategoriesQuery, ApiResponse<IReadOnlyList<CategoryDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<CategoryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<CategoryDto>>.Success(await money.GetCategoriesAsync(cancellationToken), Messages.Done);
}
