using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.FunctionalTests.Features.DataSources;

[Collection(ApiCollection.Name)]
public sealed class FundPriceTests(ApiHost host) : AdminTest(host), IAsyncLifetime
{
    private readonly string _code = "FP" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();

    public Task InitializeAsync() => Task.CompletedTask;

    /// <summary>Other tests count and rank the funds.</summary>
    public async Task DisposeAsync()
    {
        await using var context = TestDatabases.NewContext();
        await context.Funds.Where(x => x.Code == _code).ExecuteDeleteAsync();
        await Host.Services.GetRequiredService<IAppCache>().RemoveByTagAsync(CacheTags.Funds);
    }

    [Fact]
    public async Task New_prices_change_the_page_the_list_and_the_chart_to_one_number()
    {
        var code = _code;
        await using (var context = TestDatabases.NewContext())
        {
            context.Add(new Fund
            {
                Code = code,
                OfficialNameAr = code,
                OfficialNameEn = code,
                AssetManagerId = await context.AssetManagers.Select(x => x.Id).FirstAsync(),
                Performance = new FundPerformance { Price = 1, Return1Y = 60.1m, Return1YSource = ReturnSource.Provider, Return3Y = 370, Return3YSource = ReturnSource.Provider, Consistency = 60, Volatility = 20, PriceOn = Today, UpdatedAt = DateTime.UtcNow },
                Category = new FundCategoryAssignment { FundCategoryId = await context.FundCategories.Where(x => x.Slug == "equity-active").Select(x => x.Id).SingleAsync(), AssignedAt = DateTime.UtcNow }
            });
            await context.SaveChangesAsync();
        }

        await using (var scope = Host.Services.CreateAsyncScope())
        {
            var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, code, [.. Enumerable.Range(0, 500).Select(i => new PricePoint(Today.AddDays(i - 499), 100 + i * 0.1m))]));
            await work.SaveChangesAsync();
        }

        FundPerformance numbers = null!;
        for (var tries = 0; tries < 100 && numbers?.Return1YSource != ReturnSource.History; tries++)
        {
            await Task.Delay(100);
            await using var context = TestDatabases.NewContext();
            numbers = (await context.Funds.Include(x => x.Performance).AsNoTracking().SingleAsync(x => x.Code == code)).Performance!;
        }

        var caller = await SignUpAsync(NewEmail());
        var chart = (await caller.GetAsync($"/market/funds/{code}/chart?range=year")).Ok().Data;
        var page = (await caller.GetAsync($"/market/funds/{code}")).Ok().Data;
        var list = (await caller.GetAsync($"/market/funds?q={code}")).Ok().Data;
        var expected = decimal.Round((149.9m / 113.4m - 1) * 100, 1);
        Assert.Equal(expected, numbers.Return1Y);
        Assert.Equal(expected, chart.GetProperty("changePct").GetDecimal());
        Assert.Equal((expected, "history"), (page.GetProperty("return1Y").GetDecimal(), page.GetProperty("return1YSource").GetString()));
        Assert.Equal((370m, "provider"), (page.GetProperty("return3Y").GetDecimal(), page.GetProperty("return3YSource").GetString()));
        Assert.Equal(Today.ToString("yyyy-MM-dd"), page.GetProperty("priceOn").GetString());
        Assert.Equal(expected, list.GetProperty("items")[0].GetProperty("metric").GetDecimal());
        Assert.NotNull(numbers.Score);
    }
}
