using Meezan.FunctionalTests.Support;
using System.Net;

namespace Meezan.FunctionalTests.Features.Expenses;

public sealed class StatsTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Months_are_totalled_averaged_and_compared()
    {
        var caller = await SpenderAsync();

        var stats = (await caller.GetAsync("/money/stats?unit=month")).Ok().Data;

        Assert.Equal([400, 600, 250], stats.GetProperty("periods").EnumerateArray().Select(p => p.Number("total")));
        Assert.Equal("2026-10-01", stats.GetProperty("periods")[0].Text("key"));
        Assert.Equal((500, 100), (stats.Number("average"), stats.Number("compareWith")));
    }

    [Fact]
    public async Task Weeks_leave_out_rent_and_years_do_not()
    {
        var caller = await SpenderAsync();
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Rent, 4000, "2026-12-23"));

        Assert.Equal(200, (await caller.GetAsync("/money/stats?unit=week")).Ok().Data.GetProperty("periods").EnumerateArray().Last().Number("total"));
        Assert.Equal(5250, (await caller.GetAsync("/money/stats?unit=year")).Ok().Data.GetProperty("periods").EnumerateArray().Last().Number("total"));
    }

    [Fact]
    public async Task Days_have_a_shape_from_the_first_expense()
    {
        var caller = await SalariedAsync();
        (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 200))).Ok();

        var days = (await caller.GetAsync("/money/stats?unit=day")).Ok().Data.GetProperty("periods").EnumerateArray().ToList();
        Assert.Equal([0, 0, 0, 0, 0, 0, 200], days.Select(p => p.Number("total")));
        Assert.Equal("2026-12-24", days[^1].Text("key"));
        Assert.Equal(200, (await caller.GetAsync("/money/stats/breakdown?unit=day&key=2026-12-24")).Ok().Data[0].Number("total"));
    }

    [Fact]
    public async Task A_month_is_split_by_group_then_by_item()
    {
        var caller = await SpenderAsync();

        var groups = (await caller.GetAsync("/money/stats/breakdown?unit=month&key=2026-12-01")).Ok().Data;
        Assert.Equal(200, groups[0].Number("total"));
        Assert.True(groups[0].GetProperty("hasChildren").GetBoolean());

        var items = (await caller.GetAsync($"/money/stats/breakdown?unit=month&key=2026-12-01&parentId={ReferenceRows.Food}")).Ok().Data;
        Assert.Equal((ReferenceRows.Groceries, 50), (items[0].Number("categoryId"), items[0].Number("total")));
        (await caller.GetAsync("/money/stats/breakdown?unit=month&key=2026-12-07")).Expect(HttpStatusCode.NotFound);
    }

    private async Task<ApiCaller> SpenderAsync()
    {
        var caller = await SalariedAsync();
        (await caller.PostAsync("/money/expenses/bulk", new
        {
            expenses = new[]
            {
                Expense(ReferenceRows.Coffee, 400, "2026-10-10"), Expense(ReferenceRows.Coffee, 100, "2026-11-24"), Expense(ReferenceRows.Coffee, 500, "2026-11-25"),
                Expense(ReferenceRows.Groceries, 50, "2026-12-02"), Expense(ReferenceRows.Coffee, 200, "2026-12-23"),
            },
        })).Ok();
        return caller;
    }
}
