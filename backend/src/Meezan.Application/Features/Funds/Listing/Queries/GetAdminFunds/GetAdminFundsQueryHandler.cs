namespace Meezan.Application.Features.Funds.Listing.Queries.GetAdminFunds;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Funds;
using Meezan.Application.Common.Models.Response;

public class GetAdminFundsQueryHandler : IRequestHandler<GetAdminFundsQuery, ApiResponse<AdminFundsResultDto>>
{
    private readonly IFundRepository _fundRepo;

    public GetAdminFundsQueryHandler(IFundRepository fundRepo)
    {
        _fundRepo = fundRepo;
    }

    public async Task<ApiResponse<AdminFundsResultDto>> Handle(GetAdminFundsQuery request, CancellationToken cancellationToken)
    {
        var filter = new FundListFilter
        {
            Search = request.Search,
            Type = request.Type,
            Page = request.Page,
            PageSize = request.PageSize
        };
        var (items, totalCount) = await _fundRepo.QueryPagedAsync(filter, cancellationToken);
        return ApiResponse<AdminFundsResultDto>.Success(new AdminFundsResultDto(
            items,
            totalCount,
            request.Page,
            request.PageSize,
            (int)Math.Ceiling((double)totalCount / request.PageSize)));
    }
}
