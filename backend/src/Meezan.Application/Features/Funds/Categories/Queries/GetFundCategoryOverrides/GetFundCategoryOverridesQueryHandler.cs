namespace Meezan.Application.Features.Funds.Categories.Queries.GetFundCategoryOverrides;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public class GetFundCategoryOverridesQueryHandler : IRequestHandler<GetFundCategoryOverridesQuery, ApiResponse<List<FundCategoryOverride>>>
{
    private readonly IFundCategoryOverrideRepository _overrideRepo;

    public GetFundCategoryOverridesQueryHandler(IFundCategoryOverrideRepository overrideRepo)
    {
        _overrideRepo = overrideRepo;
    }

    public async Task<ApiResponse<List<FundCategoryOverride>>> Handle(GetFundCategoryOverridesQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<List<FundCategoryOverride>>.Success(await _overrideRepo.GetByFundIdAsync(request.FundId, cancellationToken));
    }
}
