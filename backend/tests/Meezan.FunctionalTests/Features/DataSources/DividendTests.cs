using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.FillStockHistory;
using Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Stocks;
using Meezan.FunctionalTests.Support;
using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.DataSources;

public sealed class DividendTests(ApiHost host) : SyncTest(host)
{
    private const string Scanner = "scanner.tradingview.com";

    [Fact]
    public async Task The_quotes_job_brings_dividends_to_the_page_and_to_those_who_saved_the_stock()
    {
        var stock = await AddStockAsync(x => x.Quote = new StockQuote { Price = 10, AsOf = Today.AddDays(-1).ToDateTime(new(12, 0), DateTimeKind.Utc), Source = "x" });
        var (past, coming) = (Today.AddDays(-30), Today.AddDays(5));
        Sources.Answer(Scanner, Scan([stock.Ticker, 10m, 0m, null, "EGP", null, null, null, null, null, 0.4m, Seconds(past), Seconds(past.AddDays(2)), 0.5m, Seconds(coming), Seconds(coming.AddDays(2))]));
        var caller = Connected(await SignUpAsync());
        (await caller.PostAsync("/favourites", new { kind = "stock", code = stock.Ticker })).Ok();

        Assert.True((await SendAsync(new RefreshStockQuotesCommand([stock.Ticker]))).IsSuccess);

        var page = await UntilAsync(caller, $"/market/stocks/{stock.Ticker}", x => x.TryGetProperty("dividends", out _));
        Assert.Equal([($"{coming:yyyy-MM-dd}", 0.5m, 5m), ($"{past:yyyy-MM-dd}", 0.4m, 4m)], page.GetProperty("dividends").EnumerateArray().Select(x => (x.Text("exDay"), x.GetProperty("amount").GetDecimal(), x.GetProperty("yieldPct").GetDecimal())));
        var saved = Assert.Single((await caller.GetAsync("/favourites/dividends")).Ok().Data.EnumerateArray());
        Assert.Equal((stock.Ticker, $"{coming:yyyy-MM-dd}"), (saved.Text("code"), saved.Text("exDay")));
    }

    [Fact]
    public async Task A_bonus_issue_replaces_the_history_and_marks_the_chart()
    {
        var stock = await AddStockAsync(x => x.Quote = new StockQuote { Price = 100, AsOf = Today.AddDays(-1).ToDateTime(new(12, 0), DateTimeKind.Utc), Source = "x" });
        var days = Enumerable.Range(1, 40).Select(i => Today.AddDays(i - 41)).ToList();
        Sources.Histories[stock.Ticker] = new(StockHistoryOutcome.Found, [.. days.Select((day, i) => new PricePoint(day, i < 30 ? 160 + i % 3 : 100))]);
        Assert.True((await SendAsync(new FillStockHistoryCommand([stock.Ticker]))).IsSuccess);
        await UntilAsync(Connected(Guest()), $"/market/stocks/{stock.Ticker}", x => x.GetProperty("chartRanges").GetArrayLength() > 0);

        Sources.Histories[stock.Ticker] = new(StockHistoryOutcome.Found, [.. days.Select((day, i) => new PricePoint(day, i < 30 ? (160 + i % 3) * 0.625m : 100))]);
        Assert.True((await SendAsync(new FillStockHistoryCommand([stock.Ticker]))).IsSuccess);

        var chart = await UntilAsync(Connected(Guest()), $"/market/stocks/{stock.Ticker}/chart?range=month", x => x.TryGetProperty("events", out _));
        var mark = Assert.Single(chart.GetProperty("events").EnumerateArray());
        Assert.Equal(("split", $"{days[30]:yyyy-MM-dd}", 0.625m), (mark.Text("kind"), mark.Text("t"), mark.GetProperty("ratio").GetDecimal()));
        Assert.InRange(chart.GetProperty("high").GetDecimal(), 100, 102);
    }

    private static long Seconds(DateOnly day) => new DateTimeOffset(day.ToDateTime(new(11, 59)), TimeSpan.Zero).ToUnixTimeSeconds();

    /// <summary>The outbox writes a moment after the command.</summary>
    private static async Task<JsonElement> UntilAsync(ApiCaller caller, string path, Func<JsonElement, bool> isReady)
    {
        for (var i = 0; i < 100; i++)
        {
            var reply = await caller.GetAsync(path);
            if (reply.Status == HttpStatusCode.OK && isReady(reply.Data)) return reply.Data;
            await Task.Delay(100);
        }

        throw new TimeoutException(path);
    }
}
