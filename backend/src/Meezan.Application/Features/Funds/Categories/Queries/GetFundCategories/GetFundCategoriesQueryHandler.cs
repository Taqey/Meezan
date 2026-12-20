using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Categories.Dtos;

namespace Meezan.Application.Features.Funds.Categories.Queries.GetFundCategories;

public sealed class GetFundCategoriesQueryHandler : IRequestHandler<GetFundCategoriesQuery, ApiResponse<List<FundCategoryDto>>>
{
    private readonly IFundCategoryRepository _categoryRepo;

    public GetFundCategoriesQueryHandler(IFundCategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<ApiResponse<List<FundCategoryDto>>> Handle(GetFundCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _categoryRepo.GetVisibleAsync(cancellationToken);
        return ApiResponse<List<FundCategoryDto>>.Success(categories.Select(c => new FundCategoryDto
        {
            Id = c.Id,
            NameAr = c.NameAr,
            NameEn = c.NameEn,
            Slug = c.Slug,
            Icon = c.Icon,
            Color = c.Color,
            IsAutoDerived = c.IsAutoDerived,
            DisplayOrder = c.DisplayOrder
        }).ToList());
    }
}
