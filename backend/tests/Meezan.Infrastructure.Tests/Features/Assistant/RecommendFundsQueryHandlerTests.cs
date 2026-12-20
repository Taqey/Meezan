using Meezan.Application.Common.Interfaces.ReadServices.Assistant;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Assistant.Dtos;
using Meezan.Application.Features.Assistant.Queries.RecommendFunds;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Infrastructure.Tests.Features.Assistant;

public sealed class RecommendFundsQueryHandlerTests
{
    [Fact]
    public async Task Handle_DelegatesToReadService_AndReturnsSuccessApiResponse()
    {
        var expected = new PaginationDto<FundRecommendationDto>
        {
            TotalItems = 1,
            TotalPages = 1,
            Items =
            [
                new FundRecommendationDto(
                    Bucket: "gold",
                    Fund: new FundListItemDto { Id = 7 },
                    Alternative: null,
                    YtdReturnPct: 12.3m,
                    LongTermLabelAr: "آخر 3 سنوات",
                    LongTermReturnPct: 45.6m,
                    IsNewFund: false,
                    FairScore: 88.5m,
                    AltYtdReturnPct: null,
                    Alternatives: [],
                    ReasonAr: "أفضل صندوق ذهب شرعي",
                    ShariahReviewNote: null)
            ]
        };

        var fakeReadService = new FakeFundRecommendationsReadService(expected);
        var sut = new RecommendFundsQueryHandler(fakeReadService);
        var buckets = new List<string> { "gold", "fi" };

        var result = await sut.Handle(new RecommendFundsQuery(buckets, HalalOnly: true), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Same(expected, result.Data);
        Assert.Equal(buckets, fakeReadService.LastBuckets);
        Assert.True(fakeReadService.LastHalalOnly);
    }

    private sealed class FakeFundRecommendationsReadService : IFundRecommendationsReadService
    {
        private readonly PaginationDto<FundRecommendationDto> _response;
        public List<string>? LastBuckets { get; private set; }
        public bool? LastHalalOnly { get; private set; }

        public FakeFundRecommendationsReadService(PaginationDto<FundRecommendationDto> response)
            => _response = response;

        public Task<PaginationDto<FundRecommendationDto>> ReadRecommendationsAsync(
            List<string> buckets,
            bool halalOnly,
            CancellationToken cancellationToken)
        {
            LastBuckets = buckets;
            LastHalalOnly = halalOnly;
            return Task.FromResult(_response);
        }
    }
}
