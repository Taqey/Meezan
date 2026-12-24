using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Expenses.Queries.GetCategories;

public sealed class GetCategoriesQueryHandler(IMoneyReadService money) : IRequestHandler<GetCategoriesQuery, ApiResponse<IReadOnlyList<CategoryDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<CategoryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<CategoryDto>>.Success(await money.GetCategoriesAsync(cancellationToken), Messages.Done);
}
