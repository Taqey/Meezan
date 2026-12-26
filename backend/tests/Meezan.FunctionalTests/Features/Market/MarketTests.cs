using Meezan.FunctionalTests.Support;
using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.Market;

public sealed class MarketTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Rows_hold_only_what_the_list_shows()
    {
        var page = (await Guest().GetAsync("/market/stocks?sort=rise" + MarketRows.OnlyThese)).Ok().Data;

        Assert.Equal(12, page.Number("totalItems"));
        var first = page.GetProperty("items")[0];
        Assert.Equal(["ticker", "name", "price", "changePct"], first.EnumerateObject().Select(p => p.Name));
        Assert.Equal("AAA11", first.Text("ticker"));
        Assert.Equal("AAA3", page.GetProperty("items")[11].Text("ticker"));
    }

    [Fact]
    public async Task Sorting_by_fair_value_says_the_gap_and_the_method()
    {
        var items = (await Guest().GetAsync("/market/stocks?sort=fairValue" + MarketRows.OnlyThese)).Ok().Data.GetProperty("items");

        // PEG 0.5 on a price of 10 gives a value of 20.
        Assert.Equal(("AAA0", -50, "peg"), (items[0].Text("ticker"), items[0].Number("metric"), items[0].Text("fairMethod")));
        Assert.Equal("graham", items[1].Text("fairMethod"));
        Assert.False(items[11].Has("metric"));
    }

    [Theory]
    [InlineData("shariah=true", 3)]
    [InlineData("q=ابو", 1)]
    [InlineData("q=aaa1", 3)]
    [InlineData("q=company 7", 1)]
    [InlineData("index=EGX 30", 3)]
    [InlineData("index=EGX30&shariah=true&size=small", 1)]
    [InlineData("size=large&size=medium", 8)]
    [InlineData("fair=below", 1)]
    [InlineData("profit=loss", 1)]
    [InlineData("pageSize=5&page=3", 12)]
    public async Task Filters_can_be_combined(string query, int total) =>
        Assert.Equal(total, (await Guest().GetAsync("/market/stocks?" + query + MarketRows.OnlyThese)).Ok().Data.Number("totalItems"));

    [Theory]
    [InlineData("/market/stocks?pageSize=51")]
    [InlineData("/market/stocks?sort=luck")]
    [InlineData("/market/funds?page=0")]
    [InlineData("/market/search?q=")]
    public async Task Bad_queries_are_refused(string path) => (await Guest().GetAsync(path)).Expect(HttpStatusCode.BadRequest);

    [Fact]
    public async Task Facets_count_what_each_choice_would_give()
    {
        var facets = (await Guest().GetAsync("/market/stocks/facets?fair=below" + MarketRows.OnlyThese)).Ok().Data;

        Assert.Equal([1, 9], facets.GetProperty("fair").EnumerateArray().Select(f => f.GetProperty("count").GetInt32()));
        Assert.Equal(1, facets.Number("shariah"));
        Assert.Equal("أغذية", facets.GetProperty("sector")[0].Text("name"));
        Assert.Equal(2, facets.Number("withoutFairValue"));
    }

    [Fact]
    public async Task A_stock_page_has_its_numbers_and_only_the_ranges_it_can_draw()
    {
        var stock = (await Guest().GetAsync("/market/stocks/aaa0")).Ok().Data;

        Assert.Equal(("أبو صفر", "أغذية", "compliant"), (stock.Text("name"), stock.Text("sector"), stock.Text("shariah")));
        Assert.Equal((20, 20), (stock.GetProperty("fair")[0].Number("value"), stock.GetProperty("fair")[0].Number("growthPct")));
        Assert.Equal(12, stock.Number("levels.r2"));
        Assert.Contains("threeYears", stock.GetProperty("chartRanges").EnumerateArray().Select(r => r.GetString()));
        Assert.DoesNotContain("fiveYears", stock.GetProperty("chartRanges").EnumerateArray().Select(r => r.GetString()));
        Assert.False(stock.Has("isFavourite"));
        Assert.Empty((await Guest().GetAsync("/market/stocks/AAA2")).Ok().Data.GetProperty("chartRanges").EnumerateArray());
        (await Guest().GetAsync("/market/stocks/NOPE")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Charts_stay_small()
    {
        var reply = (await Guest().GetAsync("/market/stocks/AAA0/chart?range=threeYears")).Ok();

        Assert.InRange(reply.Data.GetProperty("t").GetArrayLength(), 200, 250);
        Assert.Equal(reply.Data.GetProperty("t").GetArrayLength(), reply.Data.GetProperty("v").GetArrayLength());
        Assert.Equal("2026-12-23", reply.Data.GetProperty("t").EnumerateArray().Last().GetString());
        Assert.True(reply.Text.Length < 15 * 1024, $"{reply.Text.Length} bytes");
        Assert.Equal(2, (await Guest().GetAsync("/market/funds/F1/chart?range=day")).Ok().Data.GetProperty("t").GetArrayLength());
        (await Guest().GetAsync("/market/stocks/AAA0/chart?range=fiveYears")).Expect(HttpStatusCode.NotFound);
        (await Guest().GetAsync("/market/stocks/AAA2/chart")).Expect(HttpStatusCode.NotFound);
        Assert.InRange((await Guest().GetAsync("/market/indices/egx30/chart?range=year")).Ok().Data.GetProperty("t").GetArrayLength(), 200, 250);
        (await Guest().GetAsync("/market/indices/EGX33/chart")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task The_shariah_report_names_who_decided_and_uses_the_newest_standards()
    {
        var report = (await Guest().GetAsync("/market/stocks/AAA0/shariah")).Ok().Data;

        Assert.Equal(["مصفّى"], report.GetProperty("decidedBy").EnumerateArray().Select(d => d.GetString()!));
        Assert.Equal("pass", report.GetProperty("standards")[0].Text("result"));
        Assert.Equal(2.5m, report.Number("prohibitedIncome"));
        Assert.Equal("ملاحظة", report.GetProperty("opinions")[0].Text("note"));
    }

    [Fact]
    public async Task A_company_with_its_own_board_shows_no_standards()
    {
        var report = (await Guest().GetAsync("/market/stocks/AAA1/shariah")).Ok().Data;

        Assert.Equal(("compliant", true), (report.Text("state"), report.GetProperty("hasBoard").GetBoolean()));
        Assert.All(new[] { "decidedBy", "standards", "opinions" }, name => Assert.Equal(0, report.GetProperty(name).GetArrayLength()));
        Assert.False(report.Has("prohibitedIncome"));
        Assert.True((await Guest().GetAsync("/market/stocks/AAA1")).Ok().Data.GetProperty("hasBoard").GetBoolean());
        Assert.False((await Guest().GetAsync("/market/stocks/AAA0")).Ok().Data.Has("hasBoard"));
    }

    [Fact]
    public async Task Medians_need_five_values()
    {
        var medians = (await Guest().GetAsync("/market/stocks/AAA0/sector-medians")).Ok().Data;

        Assert.Equal((7, 13.5m), (medians.Number("stocks"), medians.Number("pe")));
        Assert.False(medians.Has("peg"));
    }

    /// <summary>The first seven stocks are in food: worth 500 million × 3^(i % 5), changed by i − 5 percent. The fourth has no price.</summary>
    [Fact]
    public async Task A_sectors_change_is_weighted_by_market_value()
    {
        var priced = Enumerable.Range(0, 7).Where(i => i != 3).Select(i => (Value: (decimal)Math.Pow(3, i % 5), Change: i - 5m)).ToList();
        var expected = priced.Sum(x => x.Value * x.Change) / priced.Sum(x => x.Value);

        var food = (await Guest().GetAsync("/market/sectors")).Ok().Data.EnumerateArray().Single(x => x.GetProperty("name").GetString() == "أغذية");

        Assert.InRange(food.GetProperty("changePct").GetDecimal(), expected - 0.05m, expected + 0.05m);
    }

    [Fact]
    public async Task Maps_open_from_indices_to_stocks()
    {
        Assert.Equal(3, (await Guest().GetAsync("/market/map?of=indices")).Ok().Data[0].Number("size"));
        Assert.Equal(3, (await Guest().GetAsync("/market/map?of=index:EGX30")).Ok().Data.GetArrayLength());
        var sector = (await Guest().GetAsync("/market/sectors")).Ok().Data[0];
        Assert.Equal(6, (await Guest().GetAsync($"/market/map?of=sector:{sector.Number("id")}")).Ok().Data.GetArrayLength());
        (await Guest().GetAsync("/market/map?of=planets")).Expect(HttpStatusCode.NotFound);
        (await Guest().GetAsync("/market/map?of=index:NOPE")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Fund_groups_count_their_own_funds_and_everything_below()
    {
        var categories = (await Guest().GetAsync("/market/funds/categories")).Ok().Data.EnumerateArray().ToDictionary(c => c.Text("slug"));

        Assert.Equal((6, 3), (categories["equity"].Number("count"), categories["equity"].Number("shariahCount")));
        Assert.Equal(("equity", 3), (categories["equity-active"].Text("parent"), categories["equity-active"].Number("count")));
        Assert.Equal(("equity-passive", "EGX 30", 0), (categories["equity-passive-egx30"].Text("parent"), categories["equity-passive-egx30"].Text("name"), categories["equity-passive-egx30"].Number("count")));
        Assert.Equal(["F2", "F1", "S2", "F3", "S1", "F6"], Codes((await Guest().GetAsync("/market/funds?category=equity")).Ok().Data));
        Assert.Equal(["F1", "F3", "F6", "F4"], Codes((await Guest().GetAsync("/market/funds?shariah=true")).Ok().Data));

        static IEnumerable<string> Codes(JsonElement page) => page.GetProperty("items").EnumerateArray().Select(f => f.Text("code"));
    }

    [Fact]
    public async Task A_fund_page_and_its_description()
    {
        var english = Guest();
        english.Language = "en";
        var fund = (await english.GetAsync("/market/funds/F1")).Ok().Data;
        Assert.Equal(("Fund F1", "Active", 50), (fund.Text("name"), fund.Text("category"), fund.Number("returnYtd")));
        foreach (var gone in new[] { "return3M", "return6M", "return1Y", "return3Y", "risk", "maxDrawdown", "volatility", "size", "minimum", "startYear" }) Assert.False(fund.TryGetProperty(gone, out _), gone);

        var about = (await Guest().GetAsync("/market/funds/F1/about")).Ok().Data;
        Assert.Equal("شرح", about.Text("description"));
        Assert.Equal(["F6"], about.GetProperty("similar").EnumerateArray().Select(s => s.Text("code")));
        var limits = about.GetProperty("limits").EnumerateArray().Select(x => (x.Text("name"), x.Number("min"), x.Number("max"), x.GetProperty("isDefensive").GetBoolean()));
        Assert.Equal([("أسهم", 90, 100, false), ("سيولة", 0, 10, true)], limits);
        Assert.Equal("At most 15% in one company", (await english.GetAsync("/market/funds/F1/about")).Ok().Data.GetProperty("rules")[0].GetString());
        Assert.Equal("https://example.com/f1.pdf", about.GetProperty("documents")[0].Text("url"));

        var bare = (await Guest().GetAsync("/market/funds/F2/about")).Ok().Data;
        Assert.Equal([0, 0, 0], new[] { "limits", "rules", "documents" }.Select(x => bare.GetProperty(x).GetArrayLength()));
        (await Guest().GetAsync("/market/funds/NOPE/about")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Search_finds_both_kinds()
    {
        var found = (await Guest().GetAsync("/market/search?q=أغذيه")).Ok().Data;
        Assert.Equal((5, 11, 0), (found.GetProperty("stocks").GetArrayLength(), found.Number("stocksTotal"), found.Number("fundsTotal")));
        Assert.Equal(8, (await Guest().GetAsync("/market/search?q=صندوق")).Ok().Data.Number("fundsTotal"));
    }

    [Fact]
    public async Task Purification_names_the_missing_numbers()
    {
        var done = (await Guest().PostAsync("/market/purification", new { ticker = "AAA0", method = "musaffa", dividends = 1000 })).Ok().Data;
        Assert.Equal((30, 3), (done.Number("amount"), done.Number("rate")));

        var missing = (await Guest().PostAsync("/market/purification", new { ticker = "AAA1", method = "sp", dividends = 1000 })).Ok().Data;
        Assert.Equal(["rate", "capitalGain"], missing.GetProperty("missing").EnumerateArray().Select(m => m.GetString()!));
        (await Guest().PostAsync("/market/purification", new { ticker = "NOPE", method = "sp" })).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Public_answers_follow_the_language_even_from_the_cache()
    {
        var english = Guest();
        english.Language = "en";
        Assert.Contains("بنوك", (await Guest().GetAsync("/market/sectors")).Ok().Text);
        Assert.Contains("Banks", (await english.GetAsync("/market/sectors")).Ok().Text);
        Assert.Contains("بنوك", (await Guest().GetAsync("/market/sectors")).Ok().Text);
    }

    [Fact]
    public async Task Texts_and_assumptions_are_public()
    {
        Assert.Equal(1, (await Guest().GetAsync("/legal/terms")).Ok().Data.Number("version"));
        Assert.Equal("One", (await Guest().GetAsync("/legal/privacy")).Ok().Data.GetProperty("sections")[0].Text("title"));
        (await Guest().GetAsync("/legal/nothing")).Expect(HttpStatusCode.BadRequest);

        var assumptions = (await Guest().GetAsync("/assumptions")).Ok().Data;
        Assert.Equal((13.9m, 21, 5600), (assumptions.Number("inflation"), assumptions.Number("returns.capital_preservation"), assumptions.Number("gold21")));
    }
}
