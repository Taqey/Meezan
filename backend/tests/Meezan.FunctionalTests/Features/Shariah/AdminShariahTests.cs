using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Enums.Shariah;
using Meezan.FunctionalTests.Support;
using MongoDB.Driver;
using System.Net;
using System.Net.Http.Headers;

namespace Meezan.FunctionalTests.Features.Shariah;

public sealed class AdminShariahTests(ApiHost host) : AdminTest(host)
{
    [Fact]
    public async Task One_source_saying_compliant_decides_until_it_changes_its_mind()
    {
        var admin = await AdminAsync();
        var stock = await AddStockAsync();
        var path = $"/admin/shariah/stocks/{stock.Ticker}";
        Assert.Equal("unknown", (await admin.GetAsync(path)).Ok().Data.Text("state"));

        (await admin.PutAsync($"{path}/opinions/Thndr", new { state = "nonCompliant" })).Ok();
        Assert.Equal("nonCompliant", (await admin.GetAsync(path)).Ok().Data.Text("state"));
        (await admin.PutAsync($"{path}/opinions/Kashif", new { state = "compliant", percentage = 90 })).Ok();
        var data = (await admin.GetAsync(path)).Ok().Data;
        Assert.Equal(("compliant", "Kashif", 2), (data.Text("state"), data.GetProperty("decidedBy")[0].GetString(), data.GetProperty("opinions").GetArrayLength()));
        (await admin.PutAsync($"{path}/opinions/Kashif", new { state = "unknown" })).Ok();
        Assert.Equal("nonCompliant", (await admin.GetAsync(path)).Ok().Data.Text("state"));

        (await admin.PutAsync($"{path}/opinions/Nobody", new { state = "compliant" })).Expect(HttpStatusCode.BadRequest);
        (await admin.PutAsync("/admin/shariah/stocks/NOPE/opinions/Kashif", new { state = "compliant" })).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Ratios_set_by_hand_decide_by_the_standards_and_are_reported()
    {
        var admin = await AdminAsync();
        var stock = await AddStockAsync();
        var evicted = await WatchAsync(CacheTags.Shariah);

        (await admin.PutAsync($"/admin/shariah/stocks/{stock.Ticker}/verdict", new { activityOk = true, prohibitedIncomePct = 4, interestDebtPct = 31 })).Ok();

        var saved = (await ReadStockAsync(stock.Ticker)).Shariah!;
        Assert.Equal((ShariahState.Compliant, true), (saved.State, saved.IsManual));
        Assert.Equal(["egx33", "sp", "klsi", "scholars"], saved.DecidedBy);
        await AuditOfAsync("ShariahVerdict", stock.Ticker);
        var report = await Mongo.ShariahReports.Find(x => x.Ticker == stock.Ticker).SingleAsync();
        Assert.Equal("fail", report.Standards.Single(x => x.Key == "dfm").Result);
        Assert.True(await evicted());
    }

    [Fact]
    public async Task A_state_set_by_hand_survives_opinions_and_recompute_until_released()
    {
        var admin = await AdminAsync();
        var stock = await AddStockAsync();
        var path = $"/admin/shariah/stocks/{stock.Ticker}";
        (await admin.PutAsync($"{path}/verdict", new { state = "nonCompliant" })).Ok();
        (await admin.PutAsync($"{path}/opinions/Kashif", new { state = "compliant" })).Ok();
        (await admin.PostAsync("/admin/shariah/recompute")).Ok();
        Assert.Equal("nonCompliant", (await admin.GetAsync(path)).Ok().Data.Text("state"));

        (await admin.DeleteAsync($"{path}/verdict")).Ok();

        Assert.Equal("compliant", (await admin.GetAsync(path)).Ok().Data.Text("state"));
    }

    [Fact]
    public async Task A_published_list_replaces_the_opinions_of_its_source_only()
    {
        var admin = await AdminAsync();
        var (stays, leaves) = (await AddStockAsync(), await AddStockAsync());
        foreach (var stock in new[] { stays, leaves }) (await admin.PutAsync($"/admin/shariah/stocks/{stock.Ticker}/opinions/FaisalBank", new { state = "compliant" })).Ok();
        (await admin.PutAsync($"/admin/shariah/stocks/{leaves.Ticker}/opinions/Kashif", new { state = "nonCompliant" })).Ok();

        var result = (await admin.PutAsync("/admin/shariah/sources/FaisalBank/opinions", new { reportedOn = "2026-12-01", compliant = new[] { stays.Ticker, "NOPE" }, nonCompliant = Array.Empty<string>() })).Ok().Data;

        Assert.Equal((1, "NOPE"), (result.Number("saved"), result.GetProperty("unknown")[0].GetString()));
        Assert.Equal("compliant", (await admin.GetAsync($"/admin/shariah/stocks/{stays.Ticker}")).Ok().Data.Text("state"));
        Assert.Equal("nonCompliant", (await admin.GetAsync($"/admin/shariah/stocks/{leaves.Ticker}")).Ok().Data.Text("state"));
        var both = new[] { stays.Ticker };
        (await admin.PutAsync("/admin/shariah/sources/FaisalBank/opinions", new { reportedOn = "2026-12-01", compliant = both, nonCompliant = both })).Expect(HttpStatusCode.BadRequest);
        (await admin.PutAsync("/admin/shariah/sources/FaisalBank/opinions", new { reportedOn = "2026-12-01", compliant = new[] { "NOPE" }, nonCompliant = Array.Empty<string>() })).Expect(HttpStatusCode.NotFound);
        Assert.Equal("compliant", (await admin.GetAsync($"/admin/shariah/stocks/{stays.Ticker}")).Ok().Data.Text("state"));
    }

    [Fact]
    public async Task Only_a_pdf_is_kept_as_a_report()
    {
        var admin = await AdminAsync();
        Assert.Equal(HttpStatusCode.OK, await UploadAsync(admin, "Ostoul", "%PDF-1.7 text"u8.ToArray()));
        Assert.Equal(HttpStatusCode.BadRequest, await UploadAsync(admin, "Ostoul", "<html>"u8.ToArray()));
        Assert.Equal(HttpStatusCode.BadRequest, await UploadAsync(admin, "..%2Fevil", "%PDF-1.7"u8.ToArray()));

        Assert.StartsWith("%PDF-1.7", (await admin.GetAsync("/admin/shariah/reports/Ostoul")).Ok().Text);
        Assert.Contains((await admin.GetAsync("/admin/shariah/reports")).Ok().Data.EnumerateArray(), x => x.Text("source") == "Ostoul" && x.GetProperty("exists").GetBoolean());
        (await Guest().GetAsync("/admin/shariah/reports/Ostoul")).Expect(HttpStatusCode.Unauthorized);
    }

    private async Task<HttpStatusCode> UploadAsync(ApiCaller admin, string source, byte[] file)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/admin/shariah/reports/{source}") { Content = new MultipartFormDataContent { { new ByteArrayContent(file), "file", "list.pdf" } } };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", admin.AccessToken);
        return (await Host.CreateClient().SendAsync(request)).StatusCode;
    }
}
