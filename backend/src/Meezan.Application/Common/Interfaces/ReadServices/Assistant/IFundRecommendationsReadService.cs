using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Assistant.Dtos;

namespace Meezan.Application.Common.Interfaces.ReadServices.Assistant;

public interface IFundRecommendationsReadService
{
    Task<PaginationDto<FundRecommendationDto>> ReadRecommendationsAsync(
        List<string> buckets,
        bool halalOnly,
        CancellationToken cancellationToken);
}
