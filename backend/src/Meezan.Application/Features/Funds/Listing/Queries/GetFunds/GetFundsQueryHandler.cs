using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Funds.Listing.Queries.GetFunds;

public sealed class GetFundsQueryHandler : IRequestHandler<GetFundsQuery, ApiResponse<FundListResultDto>>
{
    private readonly IFundsListReadService _readService;

    public GetFundsQueryHandler(IFundsListReadService readService)
    {
        _readService = readService;
    }

    public Task<ApiResponse<FundListResultDto>> Handle(GetFundsQuery request, CancellationToken cancellationToken)
        => _readService.GetFundsAsync(request, cancellationToken);
}
