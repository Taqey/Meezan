using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.AddFunds;
using Meezan.Application.Features.DataSources.Commands.CheckNewFunds;
using Meezan.Application.Features.DataSources.Commands.FillFundGaps;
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
    private const string List = "/sitemap.xml";

    [Fact]
    public async Task Prices_are_stored_on_the_day_the_page_says()
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(100));
        await PageAsync(code, "101.5", "2026-12-22");

        var result = await SendAsync(new RefreshFundPricesCommand([code]));

        Assert.True(result.IsSuccess, result.Message);
        await HistoryUntilAsync(code, points => points.SequenceEqual([new(new(2026, 12, 22), 101.5m)]));
        Assert.Equal(new DateOnly(2026, 12, 22), (await NumbersUntilAsync(code, n => n.Price == 101.5m)).PriceOn);
    }

    [Theory]
    [InlineData("101", null, "2026-12-20")]
    [InlineData("0", "2026-12-22", "2026-12-20")]
    [InlineData("95", "2026-10-27", "older")]
    [InlineData("8", "2026-12-22", "REVIEW")]
    public async Task A_price_that_cannot_be_believed_changes_nothing_and_is_reported(string price, string? day, string reason)
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(100));
        await PageAsync(code, price, day);

        var result = await SendAsync(new RefreshFundPricesCommand([code]));

        Assert.Equal((0, 1), (result.Data!.Updated, result.Data.Skipped));
        Assert.Contains(result.Data.Notes, note => note.Contains(code) && note.Contains(reason));
        Assert.Equal((100m, new DateOnly(2026, 12, 20)), await PriceOfAsync(code));
    }

    [Fact]
    public async Task After_the_job_the_list_the_page_and_the_chart_show_one_yearly_return()
    {
        int category;
        await using (var context = TestDatabases.NewContext()) category = (await context.FundCategories.SingleAsync(x => x.Slug == "equity-active")).Id;
        var code = await AddFundAsync(f =>
        {
            f.Performance = Numbers(131);
            f.Category = new FundCategoryAssignment { FundCategoryId = category, AssignedAt = DateTime.UtcNow };
            (f.Performance.Consistency, f.Performance.Volatility, f.Performance.Score) = (60, 20, 1);
        });
        var days = Enumerable.Range(0, 430).Select(i => Today.AddDays(i - 430)).Where(d => d.DayOfWeek is not (DayOfWeek.Friday or DayOfWeek.Saturday)).ToList();
        await Services.GetRequiredService<IPriceSeriesWriter>().UpsertAsync(PriceSeriesKind.Fund, code, [.. days.Select((d, i) => new PricePoint(d, 100 + i * 0.1m))]);
        await PageAsync(code, "140", $"{Today:yyyy-MM-dd}");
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
    public async Task When_the_site_says_no_or_is_broken_the_rest_is_not_asked()
    {
        var codes = new List<string>();
        for (var i = 0; i < 3; i++) codes.Add(await AddFundAsync(f => f.Performance = Numbers(100)));
        foreach (var code in codes) await PageAsync(code, "101", "2026-12-22");
        foreach (var code in codes) Sources.Answer(PageOf(code), "<html>");
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);
        Assert.Equal(3, Sources.Asked.Count);

        Sources.Refuse = true;
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);
        Assert.Equal(4, Sources.Asked.Count);
        Assert.Equal(100, (await ReadAsync(codes[0])).Performance!.Price);
    }

    [Fact]
    public async Task Prices_change_nothing_else_about_a_fund()
    {
        var code = await AddFundAsync(f => (f.OfficialNameAr, f.IsShariah, f.ManagementFeePct, f.RiskLevel, f.Performance) = ("اسمنا", true, null, null, Numbers(100)));
        await Mongo.FundDetails.InsertOneAsync(new FundDetailsDocument { Id = code, DescriptionAr = "وصفنا" });
        await PageAsync(code, "101", "2026-12-22");

        Assert.True((await SendAsync(new RefreshFundPricesCommand([code]))).IsSuccess);
        await NumbersUntilAsync(code, n => n.Price == 101);

        var saved = await ReadAsync(code);
        Assert.Equal(("اسمنا", true, null, null, null), (saved.OfficialNameAr, saved.IsShariah, saved.ManagementFeePct, saved.RiskLevel, saved.MinimumAr));
        Assert.Null(saved.Category);
        Assert.Equal("وصفنا", (await Mongo.FundDetails.Find(x => x.Id == code).SingleAsync()).DescriptionAr);
        Assert.All(Sources.Asked, url => Assert.Contains("/eg/funds/", url));
    }

    [Fact]
    public async Task A_new_fund_is_reported_once_and_added_only_by_an_admin()
    {
        var (code, manager, word, admin) = (NewTicker(), NewTicker(), NewWord(), Connected(await AdminAsync()));
        Sources.Answer(List, $"<urlset><url><loc>https://x/eg/funds/{word}?lang=ar</loc></url></urlset>");
        Sources.Answer($"/eg/funds/{word}?", Page(code, "12", "2026-12-21", $"صندوق {word}", $"{word} Fund", manager));

        var first = await SendAsync(new CheckNewFundsCommand());
        Assert.True(first.IsSuccess, first.Message);
        Assert.StartsWith($"{code}: new.", Assert.Single(first.Data!.Notes, note => note.StartsWith(code, StringComparison.Ordinal)));
        await FoundUntilAsync(code, x => x.State == nameof(FoundFundState.Reported));
        Assert.DoesNotContain((await SendAsync(new CheckNewFundsCommand())).Data!.Notes, note => note.Contains(code));
        Assert.Single(Sources.Asked, url => url.Contains(word));
        await using (var context = TestDatabases.NewContext()) Assert.False(await context.Funds.AnyAsync(x => x.Code == code));

        (await admin.PutAsync($"/admin/funds/found/{code}", new { })).Ok();
        await FoundUntilAsync(code, x => x.State == nameof(FoundFundState.Ignored));
        (await admin.PutAsync("/admin/funds/found/NOPE", new { })).Expect(HttpStatusCode.NotFound);

        (await admin.PostAsync("/admin/funds/found/add", new { codes = Array.Empty<string>() })).Expect(HttpStatusCode.BadRequest);
        Assert.Equal(1, (await admin.PostAsync("/admin/funds/found/add", new { codes = new[] { code } })).Ok().Data.GetProperty("updated").GetInt32());
        Assert.Equal((12m, new DateOnly(2026, 12, 21)), await PriceOfAsync(code));
        await using var after = TestDatabases.NewContext();
        Assert.Equal(1, await after.AssetManagers.CountAsync(x => x.Code == manager));
    }

    [Fact]
    public async Task A_fund_that_is_probably_ours_needs_a_flag_to_be_added()
    {
        var (ours, code, name) = (NewTicker(), NewTicker(), NewWord());
        await AddFundAsync(f => (f.Code, f.OfficialNameAr, f.OfficialNameEn) = (ours, $"صندوق {name}", $"{name} Fund"));
        await RememberAsync(code, FoundFundState.Reported);
        Sources.Answer(PageOf(code), Page(code, "12", "2026-12-21", $"صندوق استثمار {name}", $"{name} Mutual Fund"));

        var refused = await SendAsync(new AddFundsCommand([code]));
        Assert.Equal((0, 1), (refused.Data!.Updated, refused.Data.Skipped));
        Assert.Contains(refused.Data.Notes, note => note.StartsWith($"{code}: probably the same as {ours}", StringComparison.Ordinal));

        Assert.Equal(1, (await SendAsync(new AddFundsCommand([code], EvenIfSame: true))).Data!.Updated);
    }

    [Fact]
    public async Task Fund_gaps_backfills_missing_nav_points()
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(100));
        await PageAsync(code, "102.25", "2026-12-22");

        var result = await SendAsync(new FillFundGapsCommand([code]));

        Assert.True(result.IsSuccess, result.Message);
        Assert.Equal(1, result.Data!.Updated);
        await HistoryUntilAsync(code, points => points.Any(p => p.Day == new DateOnly(2026, 12, 20) && p.Price == 100m)
            && points.Any(p => p.Day == new DateOnly(2026, 12, 22) && p.Price == 102.25m));
    }

    private async Task FoundUntilAsync(string code, Func<SourceFundDocument, bool> isReady)
    {
        for (var i = 0; i < 100; i++)
        {
            if (await Mongo.SourceFunds.Find(x => x.Code == code).FirstOrDefaultAsync() is { } found && isReady(found)) return;
            await Task.Delay(100);
        }

        throw new TimeoutException($"{code} was not remembered.");
    }

    /// <summary>A fund of ours whose page we know, and what the page says.</summary>
    private async Task PageAsync(string code, string price, string? day)
    {
        await RememberAsync(code, FoundFundState.Ours);
        Sources.Answer(PageOf(code), Page(code, price, day, "اسم المصدر", "Source name"));
    }

    private Task RememberAsync(string code, FoundFundState state) =>
        Mongo.SourceFunds.InsertOneAsync(new SourceFundDocument { Id = Guid.NewGuid().ToString(), Code = code, Name = code, State = state.ToString(), OurCode = state == FoundFundState.Ours ? code : null, Page = $"page-{code}" });

    private static string PageOf(string code) => $"/eg/funds/page-{code}?";

    private static string Page(string code, string price, string? day, string nameAr, string nameEn, string manager = "M")
    {
        var fund = new { id = Random.Shared.Next(1_000_000, int.MaxValue), name = nameAr, nameEn, code, type = "money_market", managementFee = "2", minimumInvestment = "وثيقة واحدة", currency = "EGP", country = "EG", isIslamic = false, isActive = false, riskLevel = "medium", description = "من المصدر", updatedAt = "2026-12-24T12:08:09.152Z", assetManager = new { code = manager, name = "شركة", nameEn = "Company" }, currentPrice = price, lastPriceUpdate = day };
        return $"<html><script>self.__next_f.push([1,{JsonSerializer.Serialize("10:{\"data\":" + JsonSerializer.Serialize(new { fund }) + "}")}])</script></html>";
    }

    /// <summary>Letters only: a number in a name is an issue of a fund.</summary>
    private static string NewWord() => string.Concat(Guid.NewGuid().ToString("N").Select(c => char.IsAsciiDigit(c) ? (char)('g' + c - '0') : c));

    private static FundPerformance Numbers(decimal price) => new() { Price = price, Return3Y = 90, Return3YSource = ReturnSource.Provider, PriceOn = new(2026, 12, 20), UpdatedAt = DateTime.UtcNow };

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
