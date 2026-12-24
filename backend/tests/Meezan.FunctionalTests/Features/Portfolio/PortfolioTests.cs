using Meezan.FunctionalTests.Support;
using System.Net;

namespace Meezan.FunctionalTests.Features.Portfolio;

public sealed class PortfolioTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Picks_are_replaced_and_marked_on_the_stock()
    {
        var caller = await SignUpAsync();
        (await caller.PutAsync("/portfolio/picks", new { tickers = new[] { "AAA0", "aaa1" } })).Ok();
        (await caller.PutAsync("/portfolio/picks", new { tickers = new[] { "AAA1", "AAA2" } })).Ok();

        Assert.Equal(["AAA1", "AAA2"], (await caller.GetAsync("/portfolio/picks")).Ok().Data.GetProperty("tickers").EnumerateArray().Select(t => t.GetString()!));
        Assert.True((await caller.GetAsync("/market/stocks/AAA1")).Ok().Data.GetProperty("isPicked").GetBoolean());
        Assert.False((await caller.GetAsync("/market/stocks/AAA0")).Ok().Data.GetProperty("isPicked").GetBoolean());
        (await caller.PutAsync("/portfolio/picks", new { tickers = new[] { "NOPE" } })).Expect(HttpStatusCode.BadRequest);
        Assert.Empty((await (await SignUpAsync()).GetAsync("/portfolio/picks")).Ok().Data.GetProperty("tickers").EnumerateArray());
    }

    [Fact]
    public async Task The_amount_is_split_in_whole_shares_under_the_cap()
    {
        var caller = await SignUpAsync();

        var split = (await caller.PostAsync("/portfolio/optimize", new { tickers = new[] { "AAA0", "AAA1", "AAA7", "AAA2" }, amount = 10000, capPercent = 40 })).Ok().Data;

        Assert.Equal(["AAA2"], split.GetProperty("skipped").EnumerateArray().Select(t => t.GetString()!));
        Assert.Equal(10000, split.Number("used") + split.Number("cash"));
        var rows = split.GetProperty("rows").EnumerateArray().ToList();
        Assert.Equal(3, rows.Count);
        Assert.All(rows, r => Assert.InRange(r.Number("percent"), 0, 40));
        Assert.Equal(split.Number("used"), rows.Sum(r => r.Number("cost")));
        Assert.InRange(split.Number("volatility"), 1, 100);
    }

    [Fact]
    public async Task Two_stocks_with_history_are_needed()
    {
        var caller = await SignUpAsync();
        (await caller.PostAsync("/portfolio/optimize", new { tickers = new[] { "AAA0", "AAA2" }, amount = 10000, capPercent = 40 })).Expect(HttpStatusCode.UnprocessableEntity);
        (await caller.PostAsync("/portfolio/optimize", new { tickers = new[] { "AAA0", "AAA1" }, amount = 0, capPercent = 40 })).Expect(HttpStatusCode.BadRequest);
        (await caller.PostAsync("/portfolio/optimize", new { tickers = new[] { "AAA0", "AAA1" }, amount = 100, capPercent = 5 })).Expect(HttpStatusCode.BadRequest);
    }
}
