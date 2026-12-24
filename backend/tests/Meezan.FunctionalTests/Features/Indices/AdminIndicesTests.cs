using ClosedXML.Excel;
using Meezan.Domain.Entities.Indices;
using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.Indices;

public sealed class AdminIndicesTests(ApiHost host) : AdminTest(host)
{
    [Fact]
    public async Task A_member_is_added_reweighted_listed_and_removed()
    {
        var admin = await AdminAsync();
        var (index, stock) = (await AddIndexAsync(), await AddStockAsync());
        var path = $"/admin/indices/{index.Code}/members";

        (await admin.PutAsync($"{path}/{stock.Ticker}", new { weightPct = 10 })).Ok();
        (await admin.PutAsync($"{path}/{stock.Ticker}", new { weightPct = 12.5 })).Ok();
        var page = (await admin.GetAsync(path)).Ok().Data;
        Assert.Equal((1, 12.5m), (page.Number("totalItems"), page.GetProperty("items")[0].Number("weightPct")));
        Assert.Contains("12.5", await AuditOfAsync("IndexMembers", $"{index.Code}:{stock.Ticker}"));

        (await admin.DeleteAsync($"{path}/{stock.Ticker}")).Ok();
        (await admin.DeleteAsync($"{path}/{stock.Ticker}")).Expect(HttpStatusCode.NotFound);
        (await admin.PutAsync($"{path}/{stock.Ticker}", new { weightPct = 101 })).Expect(HttpStatusCode.BadRequest);
        (await admin.GetAsync("/admin/indices/NOPE/members")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task The_file_replaces_the_members_and_adds_new_listings()
    {
        var admin = await AdminAsync();
        var (index, staying, leaving, listing) = (await AddIndexAsync(), await AddStockAsync(), await AddStockAsync(), NewTicker());
        foreach (var stock in new[] { staying, leaving }) (await admin.PutAsync($"/admin/indices/{index.Code}/members/{stock.Ticker}", new { weightPct = 50 })).Ok();

        var data = await UploadAsync(admin, index.Code, Workbook((staying.Ticker, staying.OfficialNameAr, 60), (listing, "شركة ادراج جديد", 40)));

        Assert.Equal((2, 1, 1, 100m), (data.Number("members"), data.Number("added"), data.Number("removed"), data.Number("weightsTotal")));
        Assert.Equal(listing, data.GetProperty("newStocks")[0].GetString());
        await using var context = TestDatabases.NewContext();
        var saved = await context.Indices.Include(x => x.Constituents).SingleAsync(x => x.Id == index.Id);
        Assert.Equal([40m, 60m], saved.Constituents.Select(x => x.WeightPct!.Value).Order());
        Assert.DoesNotContain(saved.Constituents, x => x.StockId == leaving.Id);
    }

    [Fact]
    public async Task A_file_that_is_not_a_table_changes_nothing()
    {
        var admin = await AdminAsync();
        var (index, stock) = (await AddIndexAsync(), await AddStockAsync());
        (await admin.PutAsync($"/admin/indices/{index.Code}/members/{stock.Ticker}", new { weightPct = 50 })).Ok();

        Assert.Equal(HttpStatusCode.BadRequest, (await SendFileAsync(admin, index.Code, Encoding.UTF8.GetBytes("not a workbook"))).StatusCode);

        Assert.Equal(1, (await admin.GetAsync($"/admin/indices/{index.Code}/members")).Ok().Data.Number("totalItems"));
    }

    private static async Task<MarketIndex> AddIndexAsync()
    {
        await using var context = TestDatabases.NewContext();
        var index = new MarketIndex { Code = NewTicker(), OfficialNameAr = "مؤشر", NameAr = "مؤشر", NameEn = "Index" };
        context.Add(index);
        await context.SaveChangesAsync();
        return index;
    }

    private static byte[] Workbook(params (string Ticker, string Name, decimal Weight)[] rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet("Index");
        string[] headers = ["Symbol Code", "Reuters Code", "Arabic Name", "English Name", "Weight"];
        for (var i = 0; i < headers.Length; i++) sheet.Cell(1, i + 1).Value = headers[i];
        for (var i = 0; i < rows.Length; i++)
        {
            sheet.Cell(i + 2, 1).Value = "EGS00000" + i;
            sheet.Cell(i + 2, 2).Value = rows[i].Ticker + ".CA";
            sheet.Cell(i + 2, 3).Value = rows[i].Name;
            sheet.Cell(i + 2, 4).Value = "Company";
            sheet.Cell(i + 2, 5).Value = rows[i].Weight;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private async Task<JsonElement> UploadAsync(ApiCaller admin, string code, byte[] file)
    {
        using var response = await SendFileAsync(admin, code, file);
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, text);
        return JsonSerializer.Deserialize<JsonElement>(text).GetProperty("data");
    }

    private async Task<HttpResponseMessage> SendFileAsync(ApiCaller admin, string code, byte[] file)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/admin/indices/{code}/members/file") { Content = new MultipartFormDataContent { { new ByteArrayContent(file), "file", "index.xlsx" } } };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", admin.AccessToken);
        return await Host.CreateClient().SendAsync(request);
    }
}
