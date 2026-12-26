using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Domain.Entities.Funds;
using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.Funds;

public sealed class FundAdminTests(ApiHost host) : AdminTest(host)
{
    [Fact]
    public async Task Only_an_admin_gets_in()
    {
        var caller = await SignUpAsync();
        (await caller.GetAsync("/admin/funds")).Expect(HttpStatusCode.Forbidden);
        (await caller.DeleteAsync("/admin/fund-categories/equity?moveTo=money-market")).Expect(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task An_edit_shows_everywhere_and_leaves_a_record()
    {
        var (admin, code) = (await AdminAsync(), await AddFundAsync());
        var evicted = await WatchAsync(CacheTags.Fund(code));

        (await admin.PutAsync($"/admin/funds/{code}", new { isShariah = true, isActive = false, displayName = " اسم قصير ", riskLevel = 2, managementFeePct = 1.25, tracksIndex = "EGX33", descriptionAr = "شرح بإيدي" })).Ok();

        var record = await AuditOfAsync("Fund", code);
        Assert.Contains("1.25", record);
        Assert.True(await evicted());
        var fund = (await admin.GetAsync($"/admin/funds/{code}")).Ok().Data;
        Assert.Equal("اسم قصير", fund.GetProperty("displayName").GetString());
        Assert.Equal("EGX33", fund.GetProperty("tracksIndex").GetString());
        Assert.Equal("شرح بإيدي", fund.GetProperty("descriptionAr").GetString());
        Assert.True((await Mongo.FundDetails.Find(x => x.Id == code).SingleAsync()).IsWrittenByHand);
    }

    [Theory]
    [InlineData(4, 1.0, null)]
    [InlineData(2, 0.0, null)]
    [InlineData(2, 1.0, "NOPE")]
    public async Task A_wrong_field_is_refused(int risk, double fee, string? index)
    {
        var (admin, code) = (await AdminAsync(), await AddFundAsync());
        (await admin.PutAsync($"/admin/funds/{code}", new { isShariah = true, isActive = true, riskLevel = risk, managementFeePct = fee, tracksIndex = index })).Expect(HttpStatusCode.BadRequest);
        (await admin.PutAsync("/admin/funds/NOPE", new { isShariah = true, isActive = true })).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task The_list_finds_a_fund_and_says_it_needs_a_look()
    {
        var (admin, code) = (await AdminAsync(), await AddFundAsync());
        var page = (await admin.GetAsync($"/admin/funds?q={code}&needsReview=true&active=false")).Ok().Data;
        Assert.Equal(1, page.GetProperty("totalItems").GetInt32());
        Assert.False(page.GetProperty("items")[0].TryGetProperty("category", out _));
        Assert.True((await admin.GetAsync("/admin/funds/summary")).Ok().Data.GetProperty("needsReview").GetInt32() > 0);
        Assert.NotEmpty((await admin.GetAsync("/admin/managers")).Ok().Data.EnumerateArray());
    }

    [Fact]
    public async Task A_category_lives_from_creation_to_merge()
    {
        var (admin, code, a, b, child) = (await AdminAsync(), await AddFundAsync(), NewSlug(), NewSlug(), NewSlug());
        await CreateAsync(admin, a);
        await CreateAsync(admin, b);
        await CreateAsync(admin, child, a);
        (await admin.PostAsync("/admin/fund-categories", Category(a))).Expect(HttpStatusCode.Conflict);
        (await admin.PutAsync($"/admin/fund-categories/{a}", new { nameAr = "أ", nameEn = "A", sortOrder = 900, parent = child })).Expect(HttpStatusCode.BadRequest);

        var assigned = (await admin.PutAsync($"/admin/fund-categories/{a}/funds", new { codes = new[] { code, "NOPE" } })).Ok().Data;
        Assert.Equal((1, "NOPE"), (assigned.GetProperty("changed").GetInt32(), assigned.GetProperty("unknown")[0].GetString()));
        Assert.True((await admin.GetAsync($"/admin/funds/{code}")).Ok().Data.GetProperty("isManualCategory").GetBoolean());

        (await admin.DeleteAsync($"/admin/fund-categories/{a}")).Expect(HttpStatusCode.Conflict);
        (await admin.DeleteAsync($"/admin/fund-categories/{a}?moveTo={child}")).Expect(HttpStatusCode.BadRequest);
        (await admin.DeleteAsync($"/admin/fund-categories/{a}?moveTo={b}")).Ok();

        Assert.Equal(b, (await admin.GetAsync($"/admin/funds/{code}")).Ok().Data.GetProperty("category").GetString());
        var rows = (await admin.GetAsync("/admin/fund-categories")).Ok().Data.EnumerateArray().ToDictionary(x => x.GetProperty("slug").GetString()!);
        Assert.False(rows.ContainsKey(a));
        Assert.Equal(b, rows[child].GetProperty("parent").GetString());

        Assert.Equal(1, (await admin.PostAsync("/admin/fund-categories/release", new { codes = new[] { code } })).Ok().Data.GetProperty("changed").GetInt32());
        Assert.False((await admin.GetAsync($"/admin/funds/{code}")).Ok().Data.GetProperty("isManualCategory").GetBoolean());
        (await admin.DeleteAsync($"/admin/fund-categories/{b}?moveTo=money-market")).Ok();
        (await admin.DeleteAsync($"/admin/fund-categories/{child}")).Ok();
    }

    [Fact]
    public async Task The_audit_reads_back_what_changed()
    {
        var (admin, code) = (await AdminAsync(), await AddFundAsync());
        (await admin.PutAsync($"/admin/funds/{code}", new { isShariah = true, isActive = false })).Ok();
        await AuditOfAsync("Fund", code);
        var rows = (await admin.GetAsync($"/admin/audit?entity=Fund&id={code}")).Ok().Data;
        Assert.Equal(1, rows.GetProperty("totalItems").GetInt32());
        Assert.True(JsonDocument.Parse(rows.GetProperty("items")[0].GetProperty("after").GetString()!).RootElement.TryGetProperty("isShariah", out var value) && value.GetBoolean());
        (await admin.GetAsync("/admin/audit?entity=")).Ok();
        (await admin.GetAsync("/admin/audit?page=0")).Expect(HttpStatusCode.BadRequest);
        (await admin.DeleteAsync("/admin/funds/cache")).Ok();
    }

    [Fact]
    public async Task A_manager_can_be_renamed()
    {
        var code = NewTicker();
        await using (var context = TestDatabases.NewContext())
        {
            context.Add(new AssetManager { Code = code, NameAr = "قديم", NameEn = "Old" });
            await context.SaveChangesAsync();
        }

        (await (await AdminAsync()).PutAsync($"/admin/managers/{code}", new { nameAr = "جديد", nameEn = "New" })).Ok();
        await using var after = TestDatabases.NewContext();
        Assert.Equal("New", (await after.AssetManagers.SingleAsync(x => x.Code == code)).NameEn);
    }

    private static string NewSlug() => "c" + Guid.NewGuid().ToString("N")[..10];

    private static object Category(string slug, string? parent = null) => new { slug, nameAr = "نوع", nameEn = "Kind", sortOrder = 900, parent };

    private static async Task CreateAsync(ApiCaller admin, string slug, string? parent = null) => (await admin.PostAsync("/admin/fund-categories", Category(slug, parent))).Ok();
}
