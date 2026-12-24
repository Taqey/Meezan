using Meezan.FunctionalTests.Support;
using System.Net;
using System.Text;

namespace Meezan.FunctionalTests.Features.Watchlist;

public sealed class WatchTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Favourites_are_added_once_and_removed()
    {
        var caller = await SignUpAsync();
        (await caller.PostAsync("/favourites", new { kind = "stock", code = "AAA0" })).Ok();
        (await caller.PostAsync("/favourites", new { kind = "stock", code = "AAA0" })).Ok();
        (await caller.PostAsync("/favourites", new { kind = "fund", code = "F1" })).Ok();

        var list = (await caller.GetAsync("/favourites")).Ok().Data;
        Assert.Equal(2, list.GetArrayLength());
        Assert.Equal(("fund", "F1", 100), (list[0].Text("kind"), list[0].Text("code"), list[0].Number("price")));
        Assert.True((await caller.GetAsync("/market/funds/F1")).Ok().Data.GetProperty("isFavourite").GetBoolean());
        Assert.Empty((await (await SignUpAsync()).GetAsync("/favourites")).Ok().Data.EnumerateArray());

        (await caller.DeleteAsync("/favourites/stock/AAA0")).Ok();
        Assert.Equal(1, (await caller.GetAsync("/favourites")).Ok().Data.GetArrayLength());
        (await caller.PostAsync("/favourites", new { kind = "stock", code = "NOPE" })).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task An_alert_whose_price_is_reached_becomes_a_notice()
    {
        var caller = await SignUpAsync();
        var id = (await caller.PostAsync("/alerts", new { kind = "stock", code = "AAA0", rule = "priceAbove", threshold = 9 })).Ok().Data.Number("id");
        await caller.PostAsync("/alerts", new { kind = "stock", code = "AAA0", rule = "priceBelow", threshold = 9 });
        await caller.PostAsync("/alerts", new { kind = "stock", code = "AAA0", rule = "belowFairValue" });

        Assert.Equal(3, (await caller.GetAsync("/alerts")).Ok().Data.GetArrayLength());
        Assert.Equal(["alert", "alert"], Codes(await caller.GetAsync("/notices")));
        Assert.True((await caller.GetAsync("/home")).Ok().Data.GetProperty("hasNotices").GetBoolean());

        (await caller.PutAsync($"/alerts/{id}", new { isOn = false })).Ok();
        Assert.Equal(["alert"], Codes(await caller.GetAsync("/notices")));
        (await (await SignUpAsync()).DeleteAsync($"/alerts/{id}")).Expect(HttpStatusCode.NotFound);
        (await caller.DeleteAsync($"/alerts/{id}")).Ok();
    }

    [Theory]
    [InlineData("stock", "priceAbove", null)]
    [InlineData("stock", "belowFairValue", 5)]
    [InlineData("fund", "shariahChanged", null)]
    [InlineData("stock", "luck", null)]
    public async Task Bad_alerts_are_refused(string kind, string rule, int? threshold) =>
        (await (await SignUpAsync()).PostAsync("/alerts", new { kind, code = kind == "stock" ? "AAA0" : "F1", rule, threshold })).Expect(HttpStatusCode.BadRequest);

    [Fact]
    public async Task Money_notices_follow_the_settings()
    {
        var caller = await SalariedAsync();
        await caller.PostAsync("/money/commitments", new { type = "mobile", amount = 1500, everyMonths = 1, nextDue = "2026-12-26", dueDayKnown = true, paymentsLeft = 8, alreadyReserved = 0 });
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 2600));
        Assert.Equal(["dueSoon", "extrasNearLimit"], Codes(await caller.GetAsync("/notices")));

        (await caller.PutAsync("/settings", new { lang = "ar", theme = "system", hideAmounts = false, notifyDueDates = false, notifyOverspend = true, notifyPayday = true })).Ok();
        Assert.Equal(["extrasNearLimit"], Codes(await caller.GetAsync("/notices")));
    }

    [Fact]
    public async Task Support_and_devices_are_recorded()
    {
        var caller = await SignUpAsync();
        (await caller.PostAsync("/support", new { topic = "idea", message = "فكرة" })).Ok();
        (await caller.PostAsync("/support", new { topic = "idea", message = "" })).Expect(HttpStatusCode.BadRequest);
        var token = NewId();
        (await caller.PostAsync("/devices", new { token, platform = "android" })).Ok();
        (await (await SignUpAsync()).PostAsync("/devices", new { token, platform = "android" })).Ok();
        (await caller.PostAsync("/devices", new { token, platform = "fridge" })).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task The_download_opens_in_excel_and_never_runs_a_note()
    {
        var caller = await SalariedAsync();
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 85.5m, note: "=1+1, \"x\""));

        using var http = Host.CreateClient();
        http.DefaultRequestHeaders.Authorization = new("Bearer", caller.AccessToken);
        var bytes = await http.GetByteArrayAsync("/api/v1/me/export?parts=expenses,profile");

        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        var text = Encoding.UTF8.GetString(bytes[3..]);
        Assert.Contains("2026-12-24,قهوة,85.50,\"'=1+1, \"\"x\"\"\"\r\n", text);
        Assert.Contains("Mona Ahmed", text);
        (await caller.GetAsync("/me/export?parts=everything")).Expect(HttpStatusCode.BadRequest);
    }

    private static IEnumerable<string> Codes(ApiReply reply) => reply.Ok().Data.EnumerateArray().Select(n => n.Text("code"));
}
