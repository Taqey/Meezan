using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Stocks;
using Meezan.FunctionalTests.Support;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Meezan.FunctionalTests.Features.Stocks;

public sealed class AdminStocksTests(ApiHost host) : AdminTest(host)
{
    [Fact]
    public async Task Only_admins_get_in()
    {
        (await Guest().GetAsync("/admin/stocks")).Expect(HttpStatusCode.Unauthorized);
        (await (await SignUpAsync()).GetAsync("/admin/stocks")).Expect(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task A_new_listing_is_created_once_then_renamed()
    {
        var admin = await AdminAsync();
        var ticker = NewTicker();
        var body = new { officialNameAr = "شركة جديدة", currency = "EGP" };

        (await admin.PostAsync($"/admin/stocks/{ticker}", body)).Ok();
        (await admin.PostAsync($"/admin/stocks/{ticker}", body)).Expect(HttpStatusCode.Conflict);
        (await admin.PutAsync($"/admin/stocks/{ticker}", new { officialNameAr = "شركة جديدة", displayName = "الجديدة", currency = "EGP" })).Ok();

        Assert.Equal("الجديدة", (await ReadStockAsync(ticker)).NameAr);
        await AuditOfAsync("Stock", ticker, "الجديدة");
    }

    [Fact]
    public async Task Bad_input_is_refused_in_the_language_of_the_request()
    {
        var admin = await AdminAsync();
        admin.Language = "en";
        Assert.Equal("There is no such stock.", (await admin.GetAsync("/admin/stocks/NOPE")).Expect(HttpStatusCode.NotFound).Message);
        Assert.Contains("ticker", (await admin.PostAsync("/admin/stocks/lower", new { officialNameAr = "x", currency = "EGP" })).Expect(HttpStatusCode.BadRequest).Message);
        Assert.Contains("sector", (await admin.PostAsync($"/admin/stocks/{NewTicker()}", new { officialNameAr = "x", currency = "EGP", sectorId = 999999 })).Expect(HttpStatusCode.BadRequest).Message);
        Assert.Contains("currency", (await admin.PostAsync($"/admin/stocks/{NewTicker()}", new { officialNameAr = "x", currency = "ABC" })).Expect(HttpStatusCode.BadRequest).Message);
    }

    [Fact]
    public async Task Typed_numbers_give_ratios_fair_value_levels_and_a_day_in_the_chart()
    {
        var admin = await AdminAsync();
        var stock = await AddStockAsync();

        (await admin.SendPatchAsync($"/admin/stocks/{stock.Ticker}/numbers", new { price = 20, high = 21, low = 19, eps = 2, bvps = 10, sharesOutstanding = 1000 })).Ok();

        var saved = await ReadStockAsync(stock.Ticker);
        Assert.Equal((10m, 2m, 20000m), (saved.Fundamentals!.Pe, saved.Fundamentals.Pb, saved.Quote!.MarketCap));
        Assert.Equal((FairMethod.Graham, 21.21m), (saved.Valuation!.Method, saved.Valuation.Value));
        Assert.Equal((18m, 19m, 20m, 21m, 22m), (saved.Levels!.S2, saved.Levels.S1, saved.Levels.Pivot, saved.Levels.R1, saved.Levels.R2));
        await AuditOfAsync("StockNumbers", stock.Ticker);
        var history = await Host.Services.GetRequiredService<IPriceSeriesReadService>().ReadAsync(PriceSeriesKind.Stock, stock.Ticker, Today, Today);
        Assert.Equal([new PricePoint(Today, 20)], history);
    }

    [Fact]
    public async Task A_missing_number_stays_and_contradictions_are_refused()
    {
        var admin = await AdminAsync();
        var stock = await AddStockAsync(x => x.Fundamentals = new StockFundamentals { Eps = 2, Bvps = 10, AsOf = Today, Source = "x" });

        (await admin.SendPatchAsync($"/admin/stocks/{stock.Ticker}/numbers", new { eps = 3 })).Ok();
        (await admin.SendPatchAsync($"/admin/stocks/{stock.Ticker}/numbers", new { price = 30, high = 21, low = 19 })).Expect(HttpStatusCode.BadRequest);
        (await admin.SendPatchAsync($"/admin/stocks/{stock.Ticker}/numbers", new { price = 0 })).Expect(HttpStatusCode.BadRequest);

        var saved = await ReadStockAsync(stock.Ticker);
        Assert.Equal((3m, 10m), (saved.Fundamentals!.Eps, saved.Fundamentals.Bvps));
        Assert.Null(saved.Quote);
    }

    [Fact]
    public async Task The_list_says_what_needs_attention_and_never_passes_50()
    {
        var admin = await AdminAsync();
        var old = await AddStockAsync(x => x.Quote = new StockQuote { Price = 5, AsOf = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc), Source = "x" });
        var fresh = await AddStockAsync(x => x.Quote = new StockQuote { Price = 5, AsOf = new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc), Source = "x" });
        var bare = await AddStockAsync();

        Assert.Equal("stale", (await admin.GetAsync($"/admin/stocks?q={old.Ticker}")).Ok().Data.GetProperty("items")[0].Text("state"));
        Assert.Equal("ok", (await admin.GetAsync($"/admin/stocks?q={fresh.Ticker}")).Ok().Data.GetProperty("items")[0].Text("state"));
        Assert.Equal(1, (await admin.GetAsync($"/admin/stocks?state=noPrice&q={bare.Ticker}")).Ok().Data.Number("totalItems"));
        Assert.Equal(0, (await admin.GetAsync($"/admin/stocks?state=stale&q={bare.Ticker}")).Ok().Data.Number("totalItems"));
        Assert.Equal(0, (await admin.GetAsync("/admin/stocks?q=%25")).Ok().Data.Number("totalItems"));
        (await admin.GetAsync("/admin/stocks?pageSize=51")).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Hiding_a_stock_reports_unknown_tickers_and_evicts_only_what_it_touches()
    {
        var admin = await AdminAsync();
        var (stock, other) = (await AddStockAsync(), await AddStockAsync());
        var (own, list, others) = (await WatchAsync(CacheTags.Stock(stock.Ticker)), await WatchAsync(CacheTags.Stocks), await WatchAsync(CacheTags.Stock(other.Ticker)));

        var result = (await admin.PutAsync("/admin/stocks/active", new { tickers = new[] { stock.Ticker, "NOPE" }, isActive = false })).Ok().Data;

        Assert.Equal((1, "NOPE"), (result.Number("changed"), result.GetProperty("unknown")[0].GetString()));
        Assert.False((await ReadStockAsync(stock.Ticker)).IsActive);
        Assert.True(await own());
        Assert.True(await list());
        Assert.False(await others());
    }

    [Fact]
    public async Task Growth_rows_change_the_fair_value()
    {
        var admin = await AdminAsync();
        var stock = await AddStockAsync(x =>
        {
            x.Quote = new StockQuote { Price = 20, AsOf = new DateTime(2026, 12, 23, 0, 0, 0, DateTimeKind.Utc), Source = "x" };
            x.Fundamentals = new StockFundamentals { Eps = 2, AsOf = Today, Source = "x" };
        });

        var rows = new[] { new { ticker = stock.Ticker, earningsGrowthPct = 20 }, new { ticker = "NOPE", earningsGrowthPct = 5 } };
        var result = (await admin.PutAsync("/admin/stocks/growth", new { asOf = "2026-12-20", source = "Report", rows })).Ok().Data;

        var saved = await ReadStockAsync(stock.Ticker);
        Assert.Equal((0.5m, FairMethod.Peg, 40m), (saved.Fundamentals!.Peg, saved.Valuation!.Method, saved.Valuation.Value));
        Assert.Equal(1, result.Number("changed"));
        (await admin.PutAsync("/admin/stocks/growth", new { asOf = "2026-12-20", source = "Report", rows = new[] { rows[0], rows[0] } })).Expect(HttpStatusCode.BadRequest);
    }
}
