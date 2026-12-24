using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.AddFunds;
using Meezan.Application.Features.DataSources.Commands.CheckNewFunds;
using Meezan.Application.Features.DataSources.Commands.FillFundHistory;
using Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.FunctionalTests.Support;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.DataSources;

public sealed class FundRefreshTests(ApiHost host) : SyncTest(host)
{
    private const string List = "funds.list";
    private const string History = "getPerformance";

    [Fact]
    public async Task Prices_take_their_day_from_the_history_never_from_today()
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(100));
        // What the source did in December: the current price has no day and is still the one of October.
        Sources.Answer(List, Funds(Fund(code, "95", updatedAt: "2026-12-24T08:00:00Z")));
        Sources.Answer(History, Trpc(new { data = new[] { Day("2026-12-21", "101"), Day("2026-12-22", "101.5"), Day("2027-01-03", "150") } }));

        var result = await SendAsync(new RefreshFundPricesCommand([code]));

        Assert.True(result.IsSuccess, result.Message);
        await HistoryUntilAsync(code, points => points.SequenceEqual([new(new(2026, 12, 21), 101), new(new(2026, 12, 22), 101.5m)]));
        var saved = await NumbersUntilAsync(code, n => n.Price == 101.5m);
        Assert.Equal((new DateOnly(2026, 12, 22), 0.5m), (saved.PriceOn, saved.ChangePct));
        Assert.Null(saved.Return1Y);
    }

    [Fact]
    public async Task A_price_without_a_day_anywhere_changes_nothing_and_is_reported()
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(100));
        Sources.Answer(List, Funds(Fund(code, "101", updatedAt: "2026-12-24T08:00:00Z")));

        var result = await SendAsync(new RefreshFundPricesCommand([code]));

        Assert.Equal((0, 1), (result.Data!.Updated, result.Data.Skipped));
        Assert.Contains(result.Data.Notes, note => note.Contains(code) && note.Contains("REVIEW") && note.Contains("2026-12-20"));
        Assert.Equal((100m, new DateOnly(2026, 12, 20)), await PriceOfAsync(code));
    }

    [Fact]
    public async Task An_older_price_never_replaces_a_newer_one()
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(100));
        Sources.Answer(List, Funds(Fund(code, "95")));
        Sources.Answer(History, Trpc(new { data = new[] { Day("2026-10-26", "94"), Day("2026-10-27", "95") } }));

        var result = await SendAsync(new RefreshFundPricesCommand([code]));

        Assert.Contains(result.Data!.Notes, note => note.Contains(code) && note.Contains("2026-10-27") && note.Contains("older"));
        Assert.Equal((100m, new DateOnly(2026, 12, 20)), await PriceOfAsync(code));
    }

    [Fact]
    public async Task After_the_job_the_list_the_page_and_the_chart_show_one_yearly_return()
    {
        int category;
        await using (var context = TestDatabases.NewContext()) category = (await context.FundCategories.SingleAsync(x => x.Slug == "equity-active")).Id;
        var code = await AddFundAsync(f =>
        {
            f.Performance = Numbers(100);
            f.Category = new FundCategoryAssignment { FundCategoryId = category, AssignedAt = DateTime.UtcNow };
            (f.Performance.Consistency, f.Performance.Volatility, f.Performance.Score) = (60, 20, 1);
        });
        var days = Enumerable.Range(0, 430).Select(i => Today.AddDays(i - 430)).Where(d => d.DayOfWeek is not (DayOfWeek.Friday or DayOfWeek.Saturday)).ToList();
        Sources.Answer(List, Funds(Fund(code, "95")));
        Sources.Answer(History, Trpc(new { data = days.Select((d, i) => Day($"{d:yyyy-MM-dd}", $"{100 + i * 0.1m}")) }));

        Assert.True((await SendAsync(new FillFundHistoryCommand([code]))).IsSuccess);
        await NumbersUntilAsync(code, n => n.Return1YSource == ReturnSource.History);
        Sources.Answer(History, Trpc(new { data = new[] { Day($"{days[^1]:yyyy-MM-dd}", $"{100 + (days.Count - 1) * 0.1m}"), Day($"{Today:yyyy-MM-dd}", "140") } }));
        Assert.True((await SendAsync(new RefreshFundPricesCommand([code]))).IsSuccess);

        var saved = await NumbersUntilAsync(code, n => n.PriceOn == Today);
        await using (var context = TestDatabases.NewContext()) await context.Funds.Where(f => f.Code == code).ExecuteUpdateAsync(f => f.SetProperty(x => x.IsActive, true));
        try
        {
            await Services.GetRequiredService<IAppCache>().RemoveByTagAsync(CacheTags.Funds);
            var caller = Connected(Guest());
            var page = (await caller.GetAsync($"/market/funds/{code}")).Ok().Data;
            var chart = (await caller.GetAsync($"/market/funds/{code}/chart?range=thisYear")).Ok().Data;
            var row = (await caller.GetAsync($"/market/funds?q={code}")).Ok().Data.GetProperty("items")[0];

            var start = days.FindIndex(d => d >= new DateOnly(Today.Year, 1, 1));
            var expected = decimal.Round((140 / (100 + start * 0.1m) - 1) * 100, 1, MidpointRounding.AwayFromZero);
            Assert.Equal([expected, expected, expected, expected], [saved.ReturnYtd!.Value, page.GetProperty("returnYtd").GetDecimal(), chart.GetProperty("changePct").GetDecimal(), row.GetProperty("metric").GetDecimal()]);
            Assert.True(saved.Score > 40, $"FairScore is {saved.Score}, so the one of the source stayed.");
        }
        finally
        {
            await using var context = TestDatabases.NewContext();
            await context.Funds.Where(f => f.Code == code).ExecuteUpdateAsync(f => f.SetProperty(x => x.IsActive, false));
            await Host.Services.GetRequiredService<IAppCache>().RemoveByTagAsync(CacheTags.Funds);
        }
    }

    [Fact]
    public async Task A_broken_answer_writes_nothing()
    {
        var codes = new[] { await AddFundAsync(f => f.Performance = Numbers(100)), await AddFundAsync(f => f.Performance = Numbers(100)), await AddFundAsync(f => f.Performance = Numbers(100)) };
        Sources.Answer(History, Trpc(new { data = new[] { Day("2026-12-22", "101") } }));
        Sources.Answer(List, Funds(Fund(codes[0], "101")));
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);

        Sources.Answer(List, Funds(Fund(codes[0], "101"), Fund(codes[1], null), Fund(codes[2], "0")));
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);

        Sources.Answer(List, "<html>");
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);
        Assert.Equal(100, (await ReadAsync(codes[0])).Performance!.Price);
        Assert.DoesNotContain(Sources.Asked, url => url.Contains(History));
    }

    [Fact]
    public async Task A_price_ten_times_away_is_not_believed()
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(20));
        Sources.Answer(List, Funds(Fund(code, "20")));
        Sources.Answer(History, Trpc(new { data = new[] { Day("2026-12-22", "1.5") } }));

        var result = await SendAsync(new RefreshFundPricesCommand([code]));

        Assert.Equal((0, 1), (result.Data!.Updated, result.Data.Skipped));
        Assert.Contains(result.Data.Notes, note => note.Contains(code) && note.Contains("REVIEW"));
        Assert.Equal(20, (await ReadAsync(code)).Performance!.Price);
    }

    [Fact]
    public async Task Prices_change_nothing_else_about_a_fund()
    {
        var code = await AddFundAsync(f => (f.OfficialNameAr, f.IsShariah, f.ManagementFeePct, f.RiskLevel, f.Performance) = ("اسمنا", true, null, null, Numbers(100)));
        await Mongo.FundDetails.InsertOneAsync(new FundDetailsDocument { Id = code, DescriptionAr = "وصفنا" });
        Sources.Answer(List, Funds(Fund(code, "101")));
        Sources.Answer(History, Trpc(new { data = new[] { Day("2026-12-22", "101") } }));

        Assert.True((await SendAsync(new RefreshFundPricesCommand([code]))).IsSuccess);
        await NumbersUntilAsync(code, n => n.Price == 101);

        var saved = await ReadAsync(code);
        Assert.Equal(("اسمنا", true, null, null, null), (saved.OfficialNameAr, saved.IsShariah, saved.ManagementFeePct, saved.RiskLevel, saved.MinimumAr));
        Assert.Null(saved.Category);
        Assert.Equal("وصفنا", (await Mongo.FundDetails.Find(x => x.Id == code).SingleAsync()).DescriptionAr);
        Assert.All(Sources.Asked, url => Assert.True(url.Contains(List) || url.Contains(History), url));
    }

    [Fact]
    public async Task A_new_fund_is_reported_once_and_added_only_by_an_admin()
    {
        var (code, manager, word, admin) = (NewTicker(), NewTicker(), NewWord(), Connected(await AdminAsync()));
        Sources.Answer(List, Funds(Fund(code, "12", manager: manager, isActive: false, nameEn: $"{word} Fund", nameAr: $"صندوق {word}", id: Random.Shared.Next(1_000_000, int.MaxValue))));
        Sources.Answer(History, Trpc(new { data = new[] { Day("2026-12-20", "11.9"), Day("2026-12-21", "11.95"), Day("2026-12-18", "11.8") } }));

        var first = await SendAsync(new CheckNewFundsCommand());
        Assert.True(first.IsSuccess, first.Message);
        Assert.StartsWith($"{code}: new.", Assert.Single(first.Data!.Notes, note => note.StartsWith(code, StringComparison.Ordinal)));
        await FoundUntilAsync(code, x => x.State == nameof(FoundFundState.Reported));
        Assert.DoesNotContain((await SendAsync(new CheckNewFundsCommand())).Data!.Notes, note => note.Contains(code));
        Assert.DoesNotContain(Sources.Asked, url => url.Contains(History));
        await using (var context = TestDatabases.NewContext()) Assert.False(await context.Funds.AnyAsync(x => x.Code == code));

        (await admin.PutAsync($"/admin/funds/found/{code}", new { })).Ok();
        await FoundUntilAsync(code, x => x.State == nameof(FoundFundState.Ignored));
        (await admin.PutAsync("/admin/funds/found/NOPE", new { })).Expect(HttpStatusCode.NotFound);

        (await admin.PostAsync("/admin/funds/found/add", new { codes = Array.Empty<string>() })).Expect(HttpStatusCode.BadRequest);
        Assert.Equal(1, (await admin.PostAsync("/admin/funds/found/add", new { codes = new[] { code } })).Ok().Data.GetProperty("updated").GetInt32());
        Assert.Equal((11.95m, new DateOnly(2026, 12, 21)), await PriceOfAsync(code));
        await HistoryUntilAsync(code, points => points.Select(p => p.Price).SequenceEqual([11.9m, 11.95m]));
        await using var after = TestDatabases.NewContext();
        Assert.Equal(1, await after.AssetManagers.CountAsync(x => x.Code == manager));
    }

    [Fact]
    public async Task A_fund_that_is_probably_ours_needs_a_flag_to_be_added()
    {
        var (ours, code, name) = (NewTicker(), NewTicker(), NewWord());
        await AddFundAsync(f => (f.Code, f.OfficialNameAr, f.OfficialNameEn) = (ours, $"صندوق {name}", $"{name} Fund"));
        Sources.Answer(List, Funds(Fund(code, "12", isActive: false, nameEn: $"{name} Mutual Fund", nameAr: $"صندوق استثمار {name}", id: Random.Shared.Next(1_000_000, int.MaxValue))));

        var refused = await SendAsync(new AddFundsCommand([code]));
        Assert.Equal((0, 1), (refused.Data!.Updated, refused.Data.Skipped));
        Assert.Contains(refused.Data.Notes, note => note.StartsWith($"{code}: probably the same as {ours}", StringComparison.Ordinal));

        Assert.Equal(1, (await SendAsync(new AddFundsCommand([code], EvenIfSame: true))).Data!.Updated);
    }

    /// <summary>Letters only: a number in a name is an issue of a fund.</summary>
    private static string NewWord() => string.Concat(Guid.NewGuid().ToString("N").Select(c => char.IsAsciiDigit(c) ? (char)('g' + c - '0') : c));

    private async Task FoundUntilAsync(string code, Func<SourceFundDocument, bool> isReady)
    {
        for (var i = 0; i < 100; i++)
        {
            if (await Mongo.SourceFunds.Find(x => x.Code == code).FirstOrDefaultAsync() is { } found && isReady(found)) return;
            await Task.Delay(100);
        }

        throw new TimeoutException($"{code} was not remembered.");
    }

    [Fact]
    public async Task History_fills_gaps_and_replaces_only_when_asked()
    {
        var admin = Connected(await AdminAsync());
        var code = await AddFundAsync(f => f.Performance = Numbers(12));
        await Services.GetRequiredService<IPriceSeriesWriter>().UpsertAsync(PriceSeriesKind.Fund, code, [new(new(2026, 12, 21), 11)]);
        Sources.Answer(List, Funds(Fund(code, "12")));
        Sources.Answer(History, Trpc(new { data = new[] { Day("2026-12-20", "11.9"), Day("2026-12-21", "11.95"), Day("2026-12-22", "1200") } }));

        var filled = (await admin.PostAsync("/admin/funds/refresh/history", new { codes = new[] { code } })).Ok().Data;
        Assert.Contains("1 days differ", filled.GetProperty("notes").ToString());
        await HistoryUntilAsync(code, points => points.Select(p => p.Price).SequenceEqual([11.9m, 11m, 12m]));

        Assert.True((await SendAsync(new FillFundHistoryCommand([code], Overwrite: true))).IsSuccess);
        await HistoryUntilAsync(code, points => points.Select(p => p.Price).SequenceEqual([11.9m, 11.95m, 12m]));
        (await admin.PostAsync("/admin/funds/refresh/history", new { codes = Array.Empty<string>() })).Expect(HttpStatusCode.BadRequest);
        (await admin.PostAsync("/admin/funds/refresh/prices", new { codes = new[] { "NOPE" } })).Expect(HttpStatusCode.NotFound);
    }

    private static FundPerformance Numbers(decimal price) => new() { Price = price, Return3Y = 90, Return3YSource = ReturnSource.Provider, PriceOn = new(2026, 12, 20), UpdatedAt = DateTime.UtcNow };

    private static object Fund(string code, string? price, string kind = "money_market", string? updatedAt = null, string manager = "M", bool isActive = true, string nameEn = "Source name", string nameAr = "اسم المصدر", int id = 7) => new
    {
        id,
        code,
        name = nameAr,
        nameEn,
        type = kind,
        isIslamic = false,
        isActive,
        currentPrice = price,
        dailyChange = "0.4",
        returns = new Dictionary<string, string> { ["1Y"] = "33" },
        riskLevel = "medium",
        managementFee = "2",
        minimumInvestment = "وثيقة واحدة",
        currency = "EGP",
        assetManagerCode = manager,
        assetManagerName = "شركة",
        assetManagerNameEn = "Company",
        description = "من المصدر",
        updatedAt,
        totalScore = "71",
    };

    private static async Task<(decimal, DateOnly)> PriceOfAsync(string code) => (await ReadAsync(code)).Performance is { } numbers ? (numbers.Price, numbers.PriceOn) : default;

    private static async Task<FundPerformance> NumbersUntilAsync(string code, Func<FundPerformance, bool> isReady)
    {
        for (var i = 0; i < 100; i++)
        {
            if ((await ReadAsync(code)).Performance is { } numbers && isReady(numbers)) return numbers;
            await Task.Delay(100);
        }

        throw new TimeoutException($"The numbers of {code} did not change.");
    }

    private static object Day(string date, string price) => new { date, price };

    private static string Funds(params object[] funds) => Trpc(new { funds });

    private static string Trpc(object payload) => JsonSerializer.Serialize(new[] { new { result = new { data = new { json = payload } } } });

    private static async Task<Fund> ReadAsync(string code)
    {
        await using var context = TestDatabases.NewContext();
        return await context.Funds.Include(x => x.Performance).Include(x => x.Category).SingleAsync(x => x.Code == code);
    }

    private async Task HistoryUntilAsync(string code, Func<IReadOnlyList<PricePoint>, bool> isReady)
    {
        IReadOnlyList<PricePoint> points = [];
        for (var i = 0; i < 100; i++)
        {
            points = await Services.GetRequiredService<IPriceSeriesReadService>().ReadAsync(PriceSeriesKind.Fund, code, new(2026, 1, 1), new(2026, 12, 31));
            if (isReady(points)) return;
            await Task.Delay(100);
        }

        Assert.Fail("The history is " + string.Join(", ", points));
    }
}
