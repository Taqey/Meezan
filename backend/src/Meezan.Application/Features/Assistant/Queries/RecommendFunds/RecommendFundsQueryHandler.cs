using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices.Assistant;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Assistant.Dtos;

namespace Meezan.Application.Features.Assistant.Queries.RecommendFunds;

public sealed class RecommendFundsQueryHandler
    : IRequestHandler<RecommendFundsQuery, ApiResponse<PaginationDto<FundRecommendationDto>>>
{
    private readonly IFundRecommendationsReadService _readService;

    public RecommendFundsQueryHandler(IFundRecommendationsReadService readService)
    {
        _readService = readService;
    }

    public async Task<ApiResponse<PaginationDto<FundRecommendationDto>>> Handle(
        RecommendFundsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _readService.ReadRecommendationsAsync(
            request.Buckets,
            request.HalalOnly,
            cancellationToken);

        return ApiResponse<PaginationDto<FundRecommendationDto>>.Success(result);
    }
}
