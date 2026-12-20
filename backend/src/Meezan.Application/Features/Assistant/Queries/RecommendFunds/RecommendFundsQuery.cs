using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Assistant.Dtos;

namespace Meezan.Application.Features.Assistant.Queries.RecommendFunds;

public sealed record RecommendFundsQuery(
    List<string> Buckets,
    bool HalalOnly) : IRequest<ApiResponse<PaginationDto<FundRecommendationDto>>>;
