using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Details.Dtos;
using Meezan.Application.Features.Funds.Details.Queries.GetFundById;

namespace Meezan.Application.Features.Funds.Details.Queries.GetFundBySlug;

public sealed class GetFundBySlugQueryHandler : IRequestHandler<GetFundBySlugQuery, ApiResponse<FundDetailDto>>
{
    private readonly IFundRepository _fundRepo;
    private readonly IMediator _mediator;

    public GetFundBySlugQueryHandler(IFundRepository fundRepo, IMediator mediator)
    {
        _fundRepo = fundRepo;
        _mediator = mediator;
    }

    public async Task<ApiResponse<FundDetailDto>> Handle(GetFundBySlugQuery request, CancellationToken cancellationToken)
    {
        var fund = await _fundRepo.GetBySlugAsync(request.Slug, cancellationToken);
        if (fund == null) return ApiResponse<FundDetailDto>.NotFound("FundNotFound");

        return await _mediator.Send(new GetFundByIdQuery(fund.Id), cancellationToken);
    }
}
