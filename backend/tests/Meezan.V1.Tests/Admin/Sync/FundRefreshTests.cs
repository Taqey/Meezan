using System.Net;
using System.Text.Json;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Admin.Sync.Commands.AddNewFunds;
using Meezan.Application.V1.Admin.Sync.Commands.FillFundHistory;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshFundDetails;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshFundPrices;
using Meezan.Domain.Market;
using Meezan.Infrastructure.NoSqlV1.Documents;
using Meezan.V1.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Meezan.V1.Tests.Admin.Sync;

public sealed class FundRefreshTests(ApiHost host) : SyncTest(host)
{
    private const string List = "funds.list";

    [Fact]
    public async Task Prices_and_returns_are_written_with_the_day_of_the_source()
    {
        var code = await AddFundAsync(f => f.Performance = Numbers(100));
        Sources.Answer(List, Funds(Fund(code, "101.5", updatedAt: "2026-12-22T10:00:00Z")));

        var result = await SendAsync(new RefreshFundPricesCommand([code]));

        Assert.True(result.IsSuccess, result.Message);
        var saved = (await ReadAsync(code)).Performance!;
        Assert.Equal((101.5m, new DateOnly(2026, 12, 22), 0.4m, 33m, 90m), (saved.Price, saved.PriceOn, saved.ChangePct, saved.Return1Y, saved.Return3Y));
        await HistoryUntilAsync(code, points => points.Count == 1 && points[0].Price == 101.5m);
    }

    [Fact]
    public async Task A_broken_answer_writes_nothing()
    {
        var codes = new[] { await AddFundAsync(f => f.Performance = Numbers(100)), await AddFundAsync(f => f.Performance = Numbers(100)), await AddFundAsync(f => f.Performance = Numbers(100)) };
        Sources.Answer(List, Funds(Fund(codes[0], "101")));
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);

        Sources.Answer(List, Funds(Fund(codes[0], "101"), Fund(codes[1], null), Fund(codes[2], "0")));
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);

        Sources.Answer(List, "<html>");
        Assert.False((await SendAsync(new RefreshFundPricesCommand(codes))).IsSuccess);
        Assert.Equal(100, (await ReadAsync(codes[0])).Performance!.Price);
    }

    [Fact]
    public async Task A_price_in_piasters_is_not_believed()
    {
        var (code, other) = (await AddFundAsync(f => f.Performance = Numbers(20)), await AddFundAsync(f => f.Performance = Numbers(20)));
        Sources.Answer(List, Funds(Fund(code, "2000"), Fund(other, "20.1")));

        var result = await SendAsync(new RefreshFundPricesCommand([code, other]));

        Assert.Equal((1, 1), (result.Data!.Updated, result.Data.Skipped));
        Assert.Contains(result.Data.Notes, note => note.Contains(code) && note.Contains("REVIEW"));
        Assert.Equal(20, (await ReadAsync(code)).Performance!.Price);
    }

    [Fact]
    public async Task Details_keep_what_the_admin_decided()
    {
        var code = await AddFundAsync(f => (f.DisplayName, f.IsShariah, f.ManagementFeePct, f.Performance) = ("اسمي", true, 1.1m, Numbers(100)));
        await Mongo.FundDetails.InsertOneAsync(new FundDetailsDocument { Id = code, DescriptionAr = "بإيدي", IsWrittenByHand = true });
        Sources.Answer(List, Funds(Fund(code, "100")));
        Sources.Answer("getAnalysis", Trpc(new { scores = new { performance = 80, total = 71 }, rawMetrics = new { volatility = 3.2, maxDrawdown = 5, consistency = 60, sharpeRatio = 1.4 } }));
        Sources.Answer("getCompeting", Trpc(new[] { Fund("F1", "1"), Fund("F2", "1") }));

        var result = await SendAsync(new RefreshFundDetailsCommand([code]));

        Assert.True(result.IsSuccess, result.Message);
        Assert.Contains(result.Data!.Notes, note => note.Contains("not Shariah"));
        var saved = await ReadAsync(code);
        Assert.Equal(("اسمي", "اسم المصدر", true, 1.1m), (saved.DisplayName, saved.OfficialNameAr, saved.IsShariah, saved.ManagementFeePct));
        Assert.Equal((2, "وثيقة واحدة", 3.2m, 5m), ((int)saved.RiskLevel!, saved.MinimumAr, saved.Performance!.Volatility, saved.Performance.MaxDrawdown));
        Assert.Equal("money-market", await CategoryOfAsync(code));
        await AuditOfAsync("Sync", "fund-details");
        var details = await Mongo.FundDetails.Find(x => x.Id == code).SingleAsync();
        Assert.Equal(("بإيدي", 71d, "F1,F2"), (details.DescriptionAr, details.Analysis!.Total, string.Join(',', details.Similar)));
    }

    [Theory]
    [InlineData("equity-active", AssignmentOrigin.Auto, "equity", "equity-active")]
    [InlineData("money-market", AssignmentOrigin.Manual, "equity", "money-market")]
    [InlineData("money-market", AssignmentOrigin.Auto, "equity", "equity")]
    [InlineData("money-market", AssignmentOrigin.Auto, "something new", "money-market")]
    public async Task The_automatic_category_respects_people_and_exact_choices(string before, AssignmentOrigin origin, string kind, string after)
    {
        int category;
        await using (var context = TestDatabases.NewContext()) category = (await context.FundCategories.SingleAsync(x => x.Slug == before)).Id;
        var code = await AddFundAsync(f => f.Category = new FundCategoryAssignment { FundCategoryId = category, Origin = origin, AssignedBy = origin == AssignmentOrigin.Manual ? "test" : null, AssignedAt = DateTime.UtcNow });
        Sources.Answer(List, Funds(Fund(code, "100", kind)));

        Assert.True((await SendAsync(new RefreshFundDetailsCommand([code]))).IsSuccess);
        Assert.Equal(after, await CategoryOfAsync(code));
    }

    [Fact]
    public async Task A_new_fund_arrives_with_its_company_and_prices()
    {
        var (code, manager) = (NewTicker(), NewTicker());
        Sources.Answer(List, Funds(Fund(code, "12", manager: manager, isActive: false)));
        Sources.Answer("getPerformance", Trpc(new { data = new[] { Day("2026-12-20", "11.9"), Day("2026-12-21", "11.95"), Day("2026-12-18", "11.8") } }));

        var result = await SendAsync(new AddNewFundsCommand());

        Assert.Contains(code, (await ReadAsync(code)).Code);
        Assert.True(result.IsSuccess, result.Message);
        Assert.Equal(12, (await ReadAsync(code)).Performance!.Price);
        await HistoryUntilAsync(code, points => points.Select(p => p.Price).SequenceEqual([11.9m, 11.95m]));
        Assert.True((await SendAsync(new AddNewFundsCommand())).IsSuccess);
        await using var context = TestDatabases.NewContext();
        Assert.Equal(1, await context.AssetManagers.CountAsync(x => x.Code == manager));
    }

    [Fact]
    public async Task History_fills_gaps_and_replaces_only_when_asked()
    {
        var admin = Connected(await AdminAsync());
        var code = await AddFundAsync(f => f.Performance = Numbers(12));
        await Services.GetRequiredService<IPriceSeriesWriter>().UpsertAsync(PriceSeriesKind.Fund, code, [new(new(2026, 12, 21), 11)]);
        Sources.Answer(List, Funds(Fund(code, "12")));
        Sources.Answer("getPerformance", Trpc(new { data = new[] { Day("2026-12-20", "11.9"), Day("2026-12-21", "11.95"), Day("2026-12-22", "1200") } }));

        var filled = (await admin.PostAsync("/admin/funds/refresh/history", new { codes = new[] { code } })).Ok().Data;
        Assert.Contains("1 days differ", filled.GetProperty("notes").ToString());
        await HistoryUntilAsync(code, points => points.Select(p => p.Price).SequenceEqual([11.9m, 11m, 12m]));

        Assert.True((await SendAsync(new FillFundHistoryCommand([code], Overwrite: true))).IsSuccess);
        await HistoryUntilAsync(code, points => points.Select(p => p.Price).SequenceEqual([11.9m, 11.95m, 12m]));
        (await admin.PostAsync("/admin/funds/refresh/history", new { codes = Array.Empty<string>() })).Expect(HttpStatusCode.BadRequest);
        (await admin.PostAsync("/admin/funds/refresh/prices", new { codes = new[] { "NOPE" } })).Expect(HttpStatusCode.NotFound);
    }

    private static FundPerformance Numbers(decimal price) => new() { Price = price, Return3Y = 90, PriceOn = new(2026, 12, 20), UpdatedAt = DateTime.UtcNow };

    private static object Fund(string code, string? price, string kind = "money_market", string? updatedAt = null, string manager = "M", bool isActive = true) => new
    {
        id = 7, code, name = "اسم المصدر", nameEn = "Source name", type = kind, isIslamic = false, isActive, currentPrice = price, dailyChange = "0.4", returns = new Dictionary<string, string> { ["1Y"] = "33" },
        riskLevel = "medium", managementFee = "2", minimumInvestment = "وثيقة واحدة", currency = "EGP", assetManagerCode = manager, assetManagerName = "شركة", assetManagerNameEn = "Company", description = "من المصدر", updatedAt,
    };

    private static object Day(string date, string price) => new { date, price };

    private static string Funds(params object[] funds) => Trpc(new { funds });

    private static string Trpc(object payload) => JsonSerializer.Serialize(new[] { new { result = new { data = new { json = payload } } } });

    private static async Task<Fund> ReadAsync(string code)
    {
        await using var context = TestDatabases.NewContext();
        return await context.Funds.Include(x => x.Performance).Include(x => x.Category).SingleAsync(x => x.Code == code);
    }

    private static async Task<string> CategoryOfAsync(string code)
    {
        var id = (await ReadAsync(code)).Category!.FundCategoryId;
        await using var context = TestDatabases.NewContext();
        return (await context.FundCategories.SingleAsync(x => x.Id == id)).Slug;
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
