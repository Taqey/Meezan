using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Caching;
using Meezan.Application.Features.Stocks.Events;
using Meezan.Domain.Entities;
using Meezan.Domain.Events;
using Meezan.Domain.Services;
using Meezan.Domain.ValueObjects;
using Meezan.Infrastructure.Caching;
using Meezan.WebApi.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Meezan.Infrastructure.Tests.Architecture;

public class DddAndCachingUnitTests
{
    [Fact]
    public void TickerSymbol_NormalizesAndValidates()
    {
        var t1 = TickerSymbol.Create("  comi ");
        var t2 = TickerSymbol.Create("COMI");

        Assert.Equal("COMI", t1.Value);
        Assert.Equal(t1, t2);
        Assert.Throws<ArgumentException>(() => TickerSymbol.Create("   "));
        Assert.Throws<ArgumentException>(() => TickerSymbol.Create(new string('A', 25)));
    }

    [Fact]
    public void MoneyAmount_EnforcesNonNegativeAndCurrencyMatch()
    {
        var a = MoneyAmount.Create(100m, "egp");
        var b = MoneyAmount.Create(50.5m, "EGP");
        var sum = a.Add(b);

        Assert.Equal(150.5m, sum.Amount);
        Assert.Equal("EGP", sum.Currency);
        Assert.Throws<ArgumentOutOfRangeException>(() => MoneyAmount.Create(-1m));
        Assert.Throws<InvalidOperationException>(() => a.Add(MoneyAmount.Create(10m, "USD")));
    }

    [Fact]
    public void ShariahThresholds_EvaluatesAaoifiCompliance()
    {
        var t = ShariahThresholds.AaoifiStandard;

        Assert.True(t.IsCompliant(10m, 15m, 2m));
        Assert.False(t.IsCompliant(35m, 10m, 1m));
        Assert.False(t.IsCompliant(10m, 31m, 1m));
        Assert.False(t.IsCompliant(10m, 10m, 6m));
    }

    [Fact]
    public async Task PublicCacheControlMiddleware_AppliesHeadersOnlyToPublicMarketGets()
    {
        var middleware = new PublicCacheControlMiddleware(_ => Task.CompletedTask);

        static async Task<DefaultHttpContext> RunAsync(PublicCacheControlMiddleware mw, string method, string path)
        {
            var feature = new TestHttpResponseFeature();
            var features = new FeatureCollection();
            features.Set<IHttpRequestFeature>(new HttpRequestFeature());
            features.Set<IHttpResponseFeature>(feature);
            var ctx = new DefaultHttpContext(features);
            ctx.Request.Method = method;
            ctx.Request.Path = path;
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            await mw.InvokeAsync(ctx);
            await feature.FireOnStartingAsync();
            return ctx;
        }

        // 1. Public market GET 200 -> gets Cache-Control: public
        var ctxPublic = await RunAsync(middleware, HttpMethods.Get, "/api/stocks");
        Assert.Equal("public, max-age=120, stale-while-revalidate=300", ctxPublic.Response.Headers.CacheControl.ToString());

        // 2. Private user endpoint -> no public Cache-Control
        var ctxMe = await RunAsync(middleware, HttpMethods.Get, "/api/me/profile");
        Assert.True(string.IsNullOrEmpty(ctxMe.Response.Headers.CacheControl));

        // 3. POST to /api/stocks -> no public Cache-Control
        var ctxPost = await RunAsync(middleware, HttpMethods.Post, "/api/stocks");
        Assert.True(string.IsNullOrEmpty(ctxPost.Response.Headers.CacheControl));
    }

    private sealed class TestHttpResponseFeature : HttpResponseFeature
    {
        private readonly List<(Func<object, Task> Callback, object State)> _onStarting = new();

        public override void OnStarting(Func<object, Task> callback, object state)
            => _onStarting.Add((callback, state));

        public async Task FireOnStartingAsync()
        {
            for (var i = _onStarting.Count - 1; i >= 0; i--)
            {
                await _onStarting[i].Callback(_onStarting[i].State);
            }
        }
    }

    [Fact]
    public async Task FundCacheStateStore_ManagesVersionsAndKeys()
    {
        var cfg = new ConfigurationBuilder().Build();
        using var memCache = new MemoryCache(new MemoryCacheOptions());
        using var hybrid = new HybridRedisCacheService(cfg, memCache, NullLogger<HybridRedisCacheService>.Instance);
        var store = new FundCacheStateStore(
            hybrid,
            Options.Create(new RedisOptions { KeyPrefix = $"test:{Guid.NewGuid():N}:" }),
            cfg,
            NullLogger<FundCacheStateStore>.Instance);

        var v1 = await store.GetDatasetVersionAsync("catalog");
        Assert.Equal(1L, v1);
        Assert.EndsWith(":v1:classification:v1", store.BuildVersionedKey("classification", v1));

        await store.BumpVersionAsync("catalog");
        var v2 = await store.GetDatasetVersionAsync("catalog");
        Assert.Equal(2L, v2);
    }

    [Fact]
    public void SectorDailyCalculator_ComputesWeightedReturnAndCoverage()
    {
        var items = new[]
        {
            new SectorStockCalcItem("COMI", 750m, 0.02m, 2.0m, 100m),
            new SectorStockCalcItem("ADIB", 250m, -0.02m, -2.0m, 50m),
        };

        var result = SectorDailyCalculator.ComputeSectorDaily(
            sectorId: 1,
            tradingDate: new DateOnly(2026, 12, 16),
            stocksTotal: 2,
            totalSectorMarketCap: 1000m,
            potentialWeightSum: 1000m,
            validItems: items,
            weightingMethod: "marketCap");

        // (750*2 + 250*-2) / 1000 = 1000 / 1000 = 1.00
        Assert.Equal(1.00m, result.ChangePct);
        Assert.Equal(100m, result.CoveragePct);
        Assert.False(result.Approximate);
        Assert.Equal(1, result.Advancers);
        Assert.Equal(1, result.Decliners);

        var emptyResult = SectorDailyCalculator.ComputeSectorDaily(
            sectorId: 1,
            tradingDate: new DateOnly(2026, 12, 16),
            stocksTotal: 3,
            totalSectorMarketCap: 0m,
            potentialWeightSum: 0m,
            validItems: Array.Empty<SectorStockCalcItem>(),
            weightingMethod: "marketCap");

        Assert.Null(emptyResult.ChangePct);
        Assert.True(emptyResult.Approximate);
        Assert.Equal(0m, emptyResult.CoveragePct);
    }

    [Fact]
    public void Aggregates_RaiseDomainEvents_OnStateTransitions()
    {
        var stock = new Stock { Id = 42, Ticker = "COMI" };
        stock.AssignSector(7, isManual: true);
        stock.Deactivate("Delisted");

        Assert.Collection(
            stock.DomainEvents,
            e =>
            {
                var assigned = Assert.IsType<StockSectorAssignedDomainEvent>(e);
                Assert.Equal(42, assigned.StockId);
                Assert.Equal("COMI", assigned.Ticker);
                Assert.Equal(7, assigned.SectorId);
                Assert.True(assigned.IsManual);
            },
            e =>
            {
                var deactivated = Assert.IsType<StockDeactivatedDomainEvent>(e);
                Assert.Equal(42, deactivated.StockId);
                Assert.Equal("COMI", deactivated.Ticker);
                Assert.Equal("Delisted", deactivated.Reason);
            });

        var holding = new UserPortfolioHolding { Id = 9, UserId = "user-1" };
        holding.UpdatePosition("Gold", "Gold Fund", 15000m, "Long term");

        var holdingEvent = Assert.Single(holding.DomainEvents);
        var updated = Assert.IsType<HoldingUpdatedDomainEvent>(holdingEvent);
        Assert.Equal(9, updated.HoldingId);
        Assert.Equal("user-1", updated.UserId);
        Assert.Equal("gold", updated.Bucket);
        Assert.Equal(15000m, updated.CurrentValueEgp);
    }

    [Fact]
    public async Task StockSectorAssignedDomainEventHandler_InvalidatesIndexCache_OnlyForMatchingEvent()
    {
        var fakeCache = new FakeIndexStaticCache();
        var handler = new StockSectorAssignedDomainEventHandler(fakeCache);

        await handler.Handle(
            new DomainEventNotification(new StockDeactivatedDomainEvent(1, "COMI", "Test")),
            CancellationToken.None);
        Assert.Equal(0, fakeCache.InvalidateCalls);

        await handler.Handle(
            new DomainEventNotification(new StockSectorAssignedDomainEvent(1, "COMI", 5, true)),
            CancellationToken.None);
        Assert.Equal(1, fakeCache.InvalidateCalls);
        Assert.Null(fakeCache.LastInvalidatedIndexCode);
    }

    private sealed class FakeIndexStaticCache : IIndexStaticCache
    {
        public int InvalidateCalls { get; private set; }
        public string? LastInvalidatedIndexCode { get; private set; } = "initial";

        public Task<IndexStaticEntry?> GetAsync(string indexCode, CancellationToken ct = default)
            => Task.FromResult<IndexStaticEntry?>(null);

        public Task InvalidateAsync(string? indexCode = null, CancellationToken ct = default)
        {
            InvalidateCalls++;
            LastInvalidatedIndexCode = indexCode;
            return Task.CompletedTask;
        }
    }
}
