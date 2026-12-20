using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Assistant.Dtos;
using Meezan.Application.Features.Assistant.Models.Shariah;
using Meezan.Infrastructure.Persistence.ReadServices.Assistant;
using Meezan.Application.Features.Funds.Classification.Dtos;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Tests.Features.Assistant;

public sealed class FundRecommendationsReadServiceTests
{
    private static FundRecommendationsReadService CreateSut(
        FakeMediator mediator,
        FakeMarketCacheService cache,
        FakeFundPriceHistoryRepository? historyRepo = null)
        => new(mediator, historyRepo ?? new FakeFundPriceHistoryRepository(), cache);

    [Fact]
    public async Task ReadRecommendationsAsync_ReturnsEmpty_WhenBucketsEmptyOrWhitespace()
    {
        var mediator = new FakeMediator([]);
        var cache = new FakeMarketCacheService();
        var sut = CreateSut(mediator, cache);

        var result = await sut.ReadRecommendationsAsync(["", "   "], halalOnly: true, CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(0, result.TotalPages);
        Assert.Equal(0, mediator.CallCount);
    }

    [Fact]
    public async Task ReadRecommendationsAsync_ReturnsCachedValue_WithoutCallingMediator()
    {
        var mediator = new FakeMediator([]);
        var cache = new FakeMarketCacheService();
        var cached = new PaginationDto<FundRecommendationDto>
        {
            TotalItems = 1,
            TotalPages = 1,
            Items =
            [
                new FundRecommendationDto(
                    Bucket: "gold",
                    Fund: new FundListItemDto { Id = 99 },
                    Alternative: null,
                    YtdReturnPct: null,
                    LongTermLabelAr: "منذ التأسيس",
                    LongTermReturnPct: null,
                    IsNewFund: false,
                    FairScore: 50m,
                    AltYtdReturnPct: null,
                    Alternatives: [],
                    ReasonAr: "cached",
                    ShariahReviewNote: null)
            ]
        };
        await cache.SetAsync("assistant:rec:True:gold", cached, TimeSpan.FromMinutes(5));

        var sut = CreateSut(mediator, cache);
        var result = await sut.ReadRecommendationsAsync([" Gold ", "gold"], halalOnly: true, CancellationToken.None);

        Assert.Same(cached, result);
        Assert.Equal(0, mediator.CallCount);
    }

    [Fact]
    public async Task ReadRecommendationsAsync_ExcludesAlreadyUsedPrimaryFundAcrossBuckets()
    {
        var funds = new List<FundListItemDto>
        {
            new() { Id = 1, TypeSlug = "money_market", IsIslamic = true, Return1Y = 25m, TotalScore = 90m },
            new() { Id = 2, TypeSlug = "money_market", IsIslamic = true, Return1Y = 20m, TotalScore = 80m }
        };
        var mediator = new FakeMediator(funds);
        var cache = new FakeMarketCacheService();
        var sut = CreateSut(mediator, cache);

        var result = await sut.ReadRecommendationsAsync(["fi", "capital_preservation"], halalOnly: true, CancellationToken.None);

        Assert.Equal(2, result.TotalItems);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.Items[0].Fund.Id);
        Assert.Equal(2, result.Items[1].Fund.Id);
    }

    [Fact]
    public async Task ReadRecommendationsAsync_SetsShariahReviewNote_ForNonIslamicSectorFundWhenHalalOnly()
    {
        var funds = new List<FundListItemDto>
        {
            new()
            {
                Id = 10,
                TypeSlug = "equity",
                IsIslamic = false,
                Return1Y = 30m,
                TotalScore = 85m,
                EffectiveClassification = new EffectiveClassificationDto { LeafSlug = "sector-banking" }
            },
            new()
            {
                Id = 11,
                TypeSlug = "equity",
                IsIslamic = false,
                Return1Y = 20m,
                TotalScore = 70m,
                EffectiveClassification = new EffectiveClassificationDto { LeafSlug = "sector-telecom" }
            }
        };
        var mediator = new FakeMediator(funds);
        var cache = new FakeMarketCacheService();
        var sut = CreateSut(mediator, cache);

        var result = await sut.ReadRecommendationsAsync(["sat"], halalOnly: true, CancellationToken.None);

        Assert.Equal(1, result.TotalItems);
        Assert.Equal(1, result.TotalPages);
        Assert.Single(result.Items);
        Assert.Equal(FundShariahReviewNotes.SectorShariahReviewNote, result.Items[0].ShariahReviewNote);
        Assert.Single(result.Items[0].Alternatives);
        Assert.Equal(FundShariahReviewNotes.SectorShariahReviewNote, result.Items[0].Alternatives[0].ShariahReviewNote);
    }

    private sealed class FakeFundPriceHistoryRepository : IFundPriceHistoryRepository
    {
        public Task<List<FundPriceHistory>> GetByFundIdAsync(int fundId, CancellationToken cancellationToken = default)
            => Task.FromResult(new List<FundPriceHistory>());

        public Task<List<FundPriceHistory>> GetByFundIdAndDateRangeAsync(int fundId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<FundPriceHistory?> GetLatestAsync(int fundId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<FundPriceHistory?> GetByFundIdAndDateAsync(int fundId, DateTime date, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task<DateTime?> GetMaxDateAsync(int fundId, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task AddRangeAsync(IEnumerable<FundPriceHistory> history, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public void UpdateRange(IEnumerable<FundPriceHistory> history)
            => throw new NotSupportedException();
    }

    private sealed class FakeMarketCacheService : IMarketCacheService
    {
        private readonly Dictionary<string, object?> _store = new();
        public string ProviderName => "Fake";
        public Task<bool> PingAsync(CancellationToken ct = default) => Task.FromResult(true);

        public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
            => Task.FromResult(_store.TryGetValue(key, out var val) ? (T?)val : default);

        public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default)
        {
            _store[key] = value;
            return Task.CompletedTask;
        }

        public async Task<T> GetOrSetAsync<T>(
            string key,
            Func<CancellationToken, Task<T>> factory,
            TimeSpan? l1Ttl = null,
            TimeSpan? l2Ttl = null,
            CancellationToken ct = default)
        {
            if (_store.TryGetValue(key, out var val) && val is T typed)
                return typed;
            var created = await factory(ct);
            _store[key] = created;
            return created;
        }

        public Task RemoveAsync(string key, CancellationToken ct = default)
        {
            _store.Remove(key);
            return Task.CompletedTask;
        }

        public Task<bool> TryAcquireLockAsync(string lockKey, TimeSpan ttl, CancellationToken ct = default)
            => Task.FromResult(true);
    }

    private sealed class FakeMediator : IMediator
    {
        private readonly List<FundListItemDto> _funds;
        public int CallCount { get; private set; }

        public FakeMediator(List<FundListItemDto> funds) => _funds = funds;

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            CallCount++;
            if (request is GetFundsQuery)
            {
                var dto = new FundListResultDto
                {
                    Items = _funds,
                    TotalCount = _funds.Count,
                    Page = 1,
                    PageSize = 100,
                    TotalPages = 1
                };
                object response = ApiResponse<FundListResultDto>.Success(dto);
                return Task.FromResult((TResponse)response);
            }

            throw new NotSupportedException($"Unexpected request: {request.GetType().Name}");
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
            => throw new NotSupportedException();

        public Task<object?> Send(object request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public Task Publish(object notification, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification
            => Task.CompletedTask;
    }
}
