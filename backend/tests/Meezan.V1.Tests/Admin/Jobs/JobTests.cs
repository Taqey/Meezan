using System.Net;
using Meezan.V1.Tests.Admin.Sync;
using Meezan.V1.Tests.Support;

namespace Meezan.V1.Tests.Admin.Jobs;

public sealed class JobTests(ApiHost host) : SyncTest(host)
{
    [Fact]
    public async Task In_local_no_job_starts_and_no_request_leaves_the_machine()
    {
        var admin = await AdminAsync();
        var stock = await AddStockAsync();

        (await admin.PostAsync("/admin/jobs/quotes/run")).Expect(HttpStatusCode.Conflict);
        (await admin.PostAsync("/admin/stocks/refresh", new { tickers = new[] { stock.Ticker } })).Expect(HttpStatusCode.BadRequest);

        Assert.Empty(Sources.Asked);
    }

    [Fact]
    public async Task Jobs_are_off_until_turned_on_and_a_wrong_schedule_is_refused()
    {
        var admin = await AdminAsync();
        (await admin.PutAsync("/admin/jobs/accounts", new { isEnabled = true, schedule = "0 25 * * *" })).Expect(HttpStatusCode.BadRequest);
        (await admin.PutAsync("/admin/jobs/nothing", new { isEnabled = true })).Expect(HttpStatusCode.NotFound);
        Assert.False(Job(await JobsAsync(admin), "accounts").GetProperty("isEnabled").GetBoolean());

        (await admin.PutAsync("/admin/jobs/accounts", new { isEnabled = true, schedule = "30 7 * * 1-3" })).Ok();

        var job = Job(await JobsAsync(admin), "accounts");
        Assert.Equal((true, "30 7 * * 1-3"), (job.GetProperty("isEnabled").GetBoolean(), job.Text("schedule")));
        await AuditOfAsync("Job", "accounts");
        (await admin.PutAsync("/admin/jobs/accounts", new { isEnabled = false })).Ok();
    }

    [Fact]
    public async Task A_job_started_by_hand_runs_in_the_background_and_leaves_its_result()
    {
        var admin = Connected(await AdminAsync());

        (await admin.PostAsync("/admin/jobs/indices/run")).Ok();

        for (var i = 0; i < 100 && !Job(await JobsAsync(admin), "indices").Has("lastRunAt"); i++) await Task.Delay(100);
        var job = Job(await JobsAsync(admin), "indices");
        Assert.False(job.GetProperty("lastRunSucceeded").GetBoolean());
        Assert.False(job.GetProperty("isRunning").GetBoolean());
        Assert.NotEmpty(Sources.Asked);
    }

    [Fact]
    public async Task Health_names_each_store()
    {
        var data = (await (await AdminAsync()).GetAsync("/admin/health")).Ok().Data;
        Assert.True(data.GetProperty("sql").GetBoolean());
        Assert.True(data.GetProperty("mongo").GetBoolean());
        Assert.False(data.Has("redis"));
    }

    private static async Task<System.Text.Json.JsonElement> JobsAsync(ApiCaller admin) => (await admin.GetAsync("/admin/jobs")).Ok().Data;

    private static System.Text.Json.JsonElement Job(System.Text.Json.JsonElement jobs, string name) => jobs.EnumerateArray().Single(x => x.Text("name") == name);
}
