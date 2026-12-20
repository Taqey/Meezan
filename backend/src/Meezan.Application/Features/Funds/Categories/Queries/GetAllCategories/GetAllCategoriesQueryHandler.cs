namespace Meezan.Application.Features.Funds.Categories.Queries.GetAllCategories;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, ApiResponse<List<FundCategory>>>
{
    private readonly IFundCategoryRepository _categoryRepo;

    public GetAllCategoriesQueryHandler(IFundCategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<ApiResponse<List<FundCategory>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<List<FundCategory>>.Success(await _categoryRepo.GetAllAsync(request.IncludeDeleted, cancellationToken));
    }
}
