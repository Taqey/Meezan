using Meezan.Application.Common.Interfaces.Caching;
using Meezan.FunctionalTests.Support;
using System.Net;

namespace Meezan.FunctionalTests.Features.Settings;

public sealed class ReferenceTests(ApiHost host) : AdminTest(host)
{
    [Fact]
    public async Task A_rate_changes_for_everyone_and_is_put_back()
    {
        var admin = await AdminAsync();
        Assert.Equal(13.9m, (await Guest().GetAsync("/assumptions")).Ok().Data.GetProperty("inflation").GetDecimal());
        await SaveAsync(12.5m);
        await SaveAsync(13.9m);

        var row = (await admin.GetAsync("/admin/reference")).Ok().Data.GetProperty("assumptions").EnumerateArray().Single(a => a.GetProperty("key").GetString() == "inflation");
        Assert.Equal("CAPMAS", row.GetProperty("source").GetString());

        async Task SaveAsync(decimal value)
        {
            var evicted = await WatchAsync(CacheTags.Assumptions);
            (await admin.PutAsync("/admin/reference/assumptions/inflation", new { value, asOf = "2026-12-10", source = "CAPMAS" })).Ok();
            Assert.True(await evicted());
            Assert.Equal(value, (await Guest().GetAsync("/assumptions")).Ok().Data.GetProperty("inflation").GetDecimal());
        }
    }

    [Fact]
    public async Task The_tools_get_each_rate_with_its_date_and_never_a_zero_for_a_missing_one()
    {
        var rates = (await Guest().GetAsync("/assumptions")).Ok().Data.GetProperty("rates");
        Assert.Equal(26.5m, rates.GetProperty("bill364").GetProperty("value").GetDecimal());
        Assert.Equal(MarketRows.LastDay.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), rates.GetProperty("usd").GetProperty("on").GetString());
        Assert.False(rates.TryGetProperty("certificate", out _));
    }

    [Theory]
    [InlineData("inflation", -1, "2026-12-10", "x", HttpStatusCode.BadRequest)]
    [InlineData("inflation", 5, "2027-12-10", "x", HttpStatusCode.BadRequest)]
    [InlineData("inflation", 5, "2026-12-10", "", HttpStatusCode.BadRequest)]
    [InlineData("nothing", 5, "2026-12-10", "x", HttpStatusCode.NotFound)]
    public async Task A_wrong_rate_is_refused(string key, int value, string asOf, string source, HttpStatusCode status) =>
        (await (await AdminAsync()).PutAsync($"/admin/reference/assumptions/{key}", new { value, asOf, source })).Expect(status);

    [Fact]
    public async Task The_gold_price_changes_with_its_date()
    {
        var admin = await AdminAsync();
        (await admin.PutAsync("/admin/reference/gold/18", Gold(5000))).Expect(HttpStatusCode.BadRequest);
        (await admin.PutAsync("/admin/reference/gold/21", Gold(5))).Expect(HttpStatusCode.BadRequest);
        (await admin.PutAsync("/admin/reference/gold/21", Gold(5600))).Ok();
        Assert.Contains((await admin.GetAsync("/admin/reference")).Ok().Data.GetProperty("gold").EnumerateArray(), g => g.GetProperty("karat").GetInt32() == 21 && g.GetProperty("source").GetString() == "Test");
        Assert.Contains("5600", await AuditOfAsync("GoldPrice", "21"));
    }

    private static object Gold(decimal pricePerGram) => new { pricePerGram, pricedOn = "2026-12-23", source = "Test" };
}
