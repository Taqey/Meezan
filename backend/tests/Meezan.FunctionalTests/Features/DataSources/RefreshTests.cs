using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.RefreshIndices;
using Meezan.Application.Features.DataSources.Commands.RefreshShariah;
using Meezan.Application.Features.DataSources.Commands.RefreshStockFundamentals;
using Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;
using Meezan.Domain.Constants;
using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Enums.Users;
using Meezan.FunctionalTests.Support;
using Meezan.Infrastructure.DataSources.Indices.Values;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Net;

namespace Meezan.FunctionalTests.Features.DataSources;

public sealed class RefreshTests(ApiHost host) : SyncTest(host)
{
    private const string Scanner = "scanner.tradingview.com";
    private const string Feed = "stocks_merged.json";
    private static readonly DateTime Yesterday = new(2026, 12, 23, 14, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Prices_update_everything_computed_from_them_and_keep_the_raw_answer()
    {
        var stock = await AddStockAsync(x =>
        {
            x.Quote = new StockQuote { Price = 20, ChangePct = 1, AsOf = Yesterday, Source = "x" };
            x.Fundamentals = new StockFundamentals { Eps = 2, Bvps = 10, SharesOutstanding = 1000, AsOf = Today, Source = "x" };
        });
        Sources.Answer(Scanner, Scan([stock.Ticker, 22m, 10m, 999m, "EGP", 50m, 9m, 20m, 22m, 19m]));

        var result = await SendAsync(new RefreshStockQuotesCommand([stock.Ticker]));

        Assert.True(result.IsSuccess, result.Message);
        var saved = await ReadStockAsync(stock.Ticker);
        Assert.Equal((22m, 10m, 22000m, "TradingView"), (saved.Quote!.Price, saved.Quote.ChangePct, saved.Quote.MarketCap, saved.Quote.Source));
        Assert.Equal((11m, 2.2m), (saved.Fundamentals!.Pe, saved.Fundamentals.Pb));
        Assert.Equal((21.21m, 3.7m), (saved.Valuation!.Value, saved.Valuation.GapPct));
        Assert.Equal((18m, 21m, 24m), (saved.Levels!.S2, saved.Levels.Pivot, saved.Levels.R2));
        await AuditOfAsync("Sync", "quotes");
        Assert.Equal([new PricePoint(Today, 22)], await HistoryAsync(PriceSeriesKind.Stock, stock.Ticker));
        Assert.Contains((await Mongo.RawImports.Find(x => x.Source == Scanner).ToListAsync()).Select(x => x.Payload["body"].AsString), body => body.Contains(stock.Ticker));
    }

    [Fact]
    public async Task A_stock_the_source_does_not_know_keeps_its_price_and_is_reported()
    {
        var admin = Connected(await AdminAsync());
        var (known, missing) = (await AddStockAsync(), await AddStockAsync(x => x.Quote = new StockQuote { Price = 7, AsOf = Yesterday, Source = "x" }));
        Sources.Answer(Scanner, Scan([known.Ticker, 5m, 1m, null, "EGP", null, null, null, null, null]));

        var data = (await admin.PostAsync("/admin/stocks/refresh", new { tickers = new[] { known.Ticker, missing.Ticker } })).Ok().Data;

        Assert.Equal((1, 1), (data.Number("updated"), data.Number("skipped")));
        Assert.Equal((7m, Yesterday), ((await ReadStockAsync(missing.Ticker)).Quote!.Price, (await ReadStockAsync(missing.Ticker)).Quote!.AsOf));
        Assert.Contains(Sources.Asked, url => url.Contains($"mubasher.info/markets/EGX/stocks/{missing.Ticker}"));
        var run = await RunWithAsync(admin, missing.Ticker);
        Assert.Equal((true, 1), (run.GetProperty("succeeded").GetBoolean(), run.Number("skipped")));
    }

    [Fact]
    public async Task When_every_source_is_down_nothing_changes_and_the_run_is_marked_failed()
    {
        var admin = Connected(await AdminAsync());
        var stock = await AddStockAsync(x => x.Quote = new StockQuote { Price = 7, AsOf = Yesterday, Source = "x" });

        (await admin.PostAsync("/admin/stocks/refresh", new { tickers = new[] { stock.Ticker } })).Expect(HttpStatusCode.BadRequest);

        Assert.Equal(7, (await ReadStockAsync(stock.Ticker)).Quote!.Price);
        Assert.False((await RunWithAsync(admin, stock.Ticker)).GetProperty("succeeded").GetBoolean());
        Assert.Contains(Sources.Asked, url => url.Contains("startamarkets.com"));
    }

    [Fact]
    public async Task The_same_price_and_change_on_a_later_day_means_no_trade_and_a_big_fall_is_flagged()
    {
        var idle = await AddStockAsync(x => x.Quote = new StockQuote { Price = 5, ChangePct = 2, AsOf = Yesterday, Source = "x" });
        var split = await AddStockAsync(x => x.Quote = new StockQuote { Price = 40, AsOf = Yesterday, Source = "x" });
        Sources.Answer(Scanner, Scan([idle.Ticker, 5m, 2m, null, "EGP", null, null, null, null, null], [split.Ticker, 10m, 0m, null, "EGP", null, null, null, null, null]));

        var result = await SendAsync(new RefreshStockQuotesCommand([idle.Ticker, split.Ticker]));

        Assert.Equal(0, (await ReadStockAsync(idle.Ticker)).Quote!.ChangePct);
        Assert.Contains("REVIEW", Assert.Single(result.Data!.Notes));
    }

    [Fact]
    public async Task Company_pages_fill_the_accounts_and_the_fair_value()
    {
        var stock = await AddStockAsync(x => x.Quote = new StockQuote { Price = 20, AsOf = Yesterday, Source = "x" });
        Sources.Answer($"/stocks/{stock.Ticker}", """
            <html><body><div><span>ربحية السهم</span><span>2.00</span><span>القيمة الدفترية</span><span>10.00</span>
            <span>القيمة الاسمية</span><span>1.00</span><span>عدد أسهم الشركة الحالي</span><span>1,000,000</span></div></body></html>
            """);

        var result = await SendAsync(new RefreshStockFundamentalsCommand());

        Assert.True(result.IsSuccess);
        var saved = await ReadStockAsync(stock.Ticker);
        Assert.Equal((2m, 10m, 1_000_000L, "Mubasher"), (saved.Fundamentals!.Eps, saved.Fundamentals.Bvps, saved.Fundamentals.SharesOutstanding, saved.Fundamentals.Source));
        Assert.Equal((10m, 20_000_000m, 21.21m), (saved.Fundamentals.Pe, saved.Quote!.MarketCap, saved.Valuation!.Value));
    }

    [Fact]
    public async Task Index_values_come_from_the_scan_and_the_socket()
    {
        await using (var context = TestDatabases.NewContext())
        {
            foreach (var code in new[] { "EGX30", "EGX33" })
            {
                if (!await context.Indices.AnyAsync(x => x.Code == code)) context.Add(new MarketIndex { Code = code, OfficialNameAr = code, NameAr = code, NameEn = code });
            }

            await context.SaveChangesAsync();
        }

        Sources.Answer(Scanner, Scan(["EGX30", 50806.123m, 0.39m, null, "EGP", null, null, null, null, null]));
        Sources.Socket["EGX:SHARIAH"] = new IndexSocketValue(6035.18m, 1, 0.12m, true, null);

        Assert.True((await SendAsync(new RefreshIndicesCommand())).IsSuccess);

        await using var after = TestDatabases.NewContext();
        Assert.Equal(50806.12m, (await after.Indices.SingleAsync(x => x.Code == "EGX30")).Value);
        Assert.Equal(6035.18m, (await after.Indices.SingleAsync(x => x.Code == "EGX33")).Value);
        await AuditOfAsync("Sync", "indices");
        Assert.Contains(new PricePoint(Today, 6035.18m), await HistoryAsync(PriceSeriesKind.Index, "EGX33"));

        // The source stops at an old value: its change is no longer today's.
        Sources.Socket["EGX:SHARIAH"] = new IndexSocketValue(6035.18m, 0, 0, false, null, new DateTime(2026, 9, 26, 12, 0, 0, DateTimeKind.Utc));
        var again = await SendAsync(new RefreshIndicesCommand());
        Assert.Contains(again.Data!.Notes, x => x.Contains("EGX33") && x.Contains("2026-09-26"));
        Assert.Equal(new DateTime(2026, 9, 26, 12, 0, 0), (await after.Indices.AsNoTracking().SingleAsync(x => x.Code == "EGX33")).AsOf);
    }

    [Fact]
    public async Task The_feed_changes_verdicts_stamps_alerts_and_leaves_what_people_set()
    {
        var (stock, manual, email) = (await AddStockAsync(), await AddStockAsync(), NewEmail());
        await SignUpAsync(email);
        await using (var context = TestDatabases.NewContext())
        {
            context.Add(new ShariahVerdict { StockId = manual.Id, State = ShariahState.NonCompliant, IsManual = true, ProhibitedIncomePct = 60, InterestDebtPct = 60, DecidedAt = Yesterday });
            context.Add(new ShariahOpinion { StockId = stock.Id, Source = ShariahSources.FaisalBank, State = OpinionState.Unknown, FetchedAt = Yesterday });
            var user = (await context.Users.SingleAsync(x => x.Email == email)).Id;
            context.Add(Alert.OfStock(user, stock.Id, AlertRule.ShariahChanged, null, Yesterday));
            context.Add(Alert.OfStock(user, manual.Id, AlertRule.ShariahChanged, null, Yesterday));
            await context.SaveChangesAsync();
        }

        string Item(string ticker) => $$"""{"symbol":"{{ticker}}","core_activity_compliant":true,"sp_haram_earning_percentage":4,"loans_percentage":31,"haram_earnings_percentage":3,"category_ar":"أغذية","faisal_bank":{"status":"compliant"},"thndr":{"status":"non_compliant","note":"n"} }""";
        Sources.Answer(Feed, $"[{Item(stock.Ticker)},{Item(manual.Ticker)},{Item("NOPE")}]");

        var result = await SendAsync(new RefreshShariahCommand());

        Assert.Equal((2, 1), (result.Data!.Updated, result.Data.Skipped));
        var saved = (await ReadStockAsync(stock.Ticker)).Shariah!;
        Assert.Equal((ShariahState.Compliant, 4m, 3m), (saved.State, saved.ProhibitedIncomePct, saved.MusaffaRatePct));
        Assert.Equal(["egx33", "sp", "klsi", "scholars"], saved.DecidedBy);
        Assert.Equal((ShariahState.NonCompliant, 60m), ((await ReadStockAsync(manual.Ticker)).Shariah!.State, (await ReadStockAsync(manual.Ticker)).Shariah!.ProhibitedIncomePct));
        await using var after = TestDatabases.NewContext();
        Assert.NotNull((await after.Alerts.SingleAsync(x => x.StockId == stock.Id)).LastTriggeredAt);
        Assert.Null((await after.Alerts.SingleAsync(x => x.StockId == manual.Id)).LastTriggeredAt);
        Assert.Equal(OpinionState.Unknown, (await after.ShariahOpinions.SingleAsync(x => x.StockId == stock.Id && x.Source == ShariahSources.FaisalBank)).State);

        // The same feed again changes no verdict, so nobody is told twice.
        var stamped = (await after.Alerts.AsNoTracking().SingleAsync(x => x.StockId == stock.Id)).LastTriggeredAt;
        await SendAsync(new RefreshShariahCommand());
        Assert.Equal(stamped, (await after.Alerts.AsNoTracking().SingleAsync(x => x.StockId == stock.Id)).LastTriggeredAt);
    }

    [Fact]
    public async Task Feed_stores_ratios_only_and_skips_board_and_non_compliant_activity_stocks()
    {
        var (fresh, boardStock, haramStock) = (await AddStockAsync(), await AddStockAsync(), await AddStockAsync());
        await using (var context = TestDatabases.NewContext())
        {
            context.Add(new ShariahVerdict { StockId = boardStock.Id, State = ShariahState.Compliant, HasBoard = true, DecidedBy = ["board"], DecidedAt = Yesterday });
            context.Add(new ShariahVerdict { StockId = haramStock.Id, State = ShariahState.NonCompliant, ActivityOk = false, DecidedAt = Yesterday });
            await context.SaveChangesAsync();
        }

        Sources.Answer(Feed, $$$"""
            [
              {"symbol":"{{{fresh.Ticker}}}","core_activity_compliant":true,"sp_haram_earning_percentage":2.5,"loans_percentage":20,"haram_earnings_percentage":2.0,"aaoifi_haram_earning_per_share":0.05,"thndr":{"status":"compliant","pdf_url":"https://example.com/osool.pdf"},"musaffa":{"status":"non_compliant"}},
              {"symbol":"{{{boardStock.Ticker}}}","core_activity_compliant":false,"sp_haram_earning_percentage":90,"loans_percentage":90},
              {"symbol":"{{{haramStock.Ticker}}}","core_activity_compliant":true,"sp_haram_earning_percentage":1,"loans_percentage":5}
            ]
            """);

        var result = await SendAsync(new RefreshShariahCommand());

        Assert.Equal((1, 2), (result.Data!.Updated, result.Data.Skipped));
        var savedFresh = (await ReadStockAsync(fresh.Ticker)).Shariah!;
        Assert.Equal((ShariahState.Compliant, true, 2.5m, 20m, 0.05m), (savedFresh.State, savedFresh.ActivityOk, savedFresh.ProhibitedIncomePct, savedFresh.InterestDebtPct, savedFresh.AaoifiIncomePerShare));

        var savedBoard = (await ReadStockAsync(boardStock.Ticker)).Shariah!;
        Assert.True(savedBoard.HasBoard);
        Assert.Equal(ShariahState.Compliant, savedBoard.State);
        Assert.Null(savedBoard.ProhibitedIncomePct);

        var savedHaram = (await ReadStockAsync(haramStock.Ticker)).Shariah!;
        Assert.Equal(false, savedHaram.ActivityOk);
        Assert.Equal(ShariahState.NonCompliant, savedHaram.State);
        Assert.Null(savedHaram.ProhibitedIncomePct);

        await using var after = TestDatabases.NewContext();
        Assert.Empty(await after.ShariahOpinions.Where(x => x.StockId == fresh.Id).ToListAsync());
    }

    private static async Task<System.Text.Json.JsonElement> RunWithAsync(ApiCaller admin, string ticker)
    {
        for (var i = 0; i < 100; i++)
        {
            var runs = (await admin.GetAsync("/admin/sync-runs?source=quotes&pageSize=50")).Ok().Data.GetProperty("items").EnumerateArray();
            if (runs.FirstOrDefault(x => x.GetProperty("notes").ToString().Contains(ticker)) is { ValueKind: System.Text.Json.JsonValueKind.Object } run) return run;
            await Task.Delay(100);
        }

        throw new TimeoutException($"No sync run mentions {ticker}.");
    }

    private Task<IReadOnlyList<PricePoint>> HistoryAsync(PriceSeriesKind kind, string code) => Services.GetRequiredService<IPriceSeriesReadService>().ReadAsync(kind, code, Today, Today);
}
