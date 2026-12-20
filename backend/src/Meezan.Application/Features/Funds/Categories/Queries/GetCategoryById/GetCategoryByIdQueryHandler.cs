namespace Meezan.Application.Features.Funds.Categories.Queries.GetCategoryById;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, ApiResponse<FundCategory?>>
{
    private readonly IFundCategoryRepository _categoryRepo;

    public GetCategoryByIdQueryHandler(IFundCategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<ApiResponse<FundCategory?>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<FundCategory?>.Success(await _categoryRepo.GetByIdAsync(request.Id, cancellationToken));
    }
}
