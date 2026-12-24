using Meezan.FunctionalTests.Support;
using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.Assistant;

public sealed class AssistantTests(ApiHost host) : ApiTest(host)
{
    private static object Answers(int points, string universe = "sh") => new
    {
        answers = new { g = "grw", n = "no", h = 7, s1 = points, s2 = points, s3 = points, s4 = points, s5 = points, s6 = points, s7 = points, gd = "yes", sh = universe, tm = "off" },
    };

    [Fact]
    public async Task The_path_starts_with_the_budget()
    {
        var path = (await (await SignUpAsync()).GetAsync("/assistant")).Ok().Data;
        Assert.Equal("setup", path.Text("step.code"));
        Assert.Equal(["current", "waiting", "waiting", "waiting"], path.GetProperty("path").EnumerateArray().Select(p => p.Text("state")));

        path = (await (await SalariedAsync()).GetAsync("/assistant")).Ok().Data;
        Assert.Equal(["done", "current", "done", "waiting"], path.GetProperty("path").EnumerateArray().Select(p => p.Text("state")));
    }

    [Fact]
    public async Task The_emergency_fund_follows_savings_and_transfers()
    {
        var caller = await SalariedAsync();
        await caller.PostAsync("/money/savings/transfer", new { amount = 1800 });

        var fund = (await caller.GetAsync("/assistant/emergency")).Ok().Data;

        Assert.Equal((1800, 13500, 3), (fund.Number("saved"), fund.Number("target"), fund.Number("months")));
        Assert.True(fund.GetProperty("movedThisMonth").GetBoolean());
        Assert.Equal((0, 20), (fund.Number("suggestedTransfer"), fund.Number("percent")));
    }

    [Fact]
    public async Task The_gap_and_health_of_a_month_that_does_not_add_up()
    {
        var caller = await SalariedAsync();
        (await caller.PostAsync("/money/commitments", new { type = "car", amount = 9500, everyMonths = 1, nextDue = "2026-12-28", dueDayKnown = true })).Ok();

        Assert.Equal(500, (await caller.GetAsync("/assistant/gap")).Ok().Data.Number("shortfall"));
        Assert.Equal(500, (await caller.GetAsync("/home")).Ok().Data.Number("monthlyShortfall"));
        var health = (await caller.GetAsync("/assistant/health")).Ok().Data;
        Assert.Equal(45, health.Number("score"));
        Assert.Equal("emergency", health.Text("lowest"));
    }

    [Fact]
    public async Task Answers_are_saved_a_few_at_a_time()
    {
        var caller = await SalariedAsync();
        (await caller.GetAsync("/assistant/plan")).Expect(HttpStatusCode.NotFound);

        await caller.PutAsync("/assistant/assessment", new { answers = new { g = "car" } });
        var saved = (await caller.PutAsync("/assistant/assessment", new { answers = new { h = 4 } })).Ok().Data;

        Assert.Equal((2, 13), (saved.Number("answered"), saved.Number("total")));
        Assert.Equal((4, "car"), (saved.Number("answers.h"), saved.Text("answers.g")));
        Assert.True((await caller.GetAsync("/assistant")).Ok().Data.GetProperty("path")[3].GetProperty("started").GetBoolean());
    }

    [Theory]
    [InlineData("""{"answers":{"h":3}}""")]
    [InlineData("""{"answers":{"h":"4"}}""")]
    [InlineData("""{"answers":{"unknown":1}}""")]
    [InlineData("""{"answers":{}}""")]
    [InlineData("""{}""")]
    public async Task Answers_outside_the_choices_are_refused(string body) =>
        (await (await SalariedAsync()).PutAsync("/assistant/assessment", JsonSerializer.Deserialize<JsonElement>(body))).Expect(HttpStatusCode.BadRequest);

    [Fact]
    public async Task The_plan_names_funds_and_keeps_the_chosen_amounts()
    {
        var caller = await SalariedAsync();
        await caller.PostAsync("/money/savings", new { kind = "cash", amount = 9000 });
        (await caller.PutAsync("/assistant/assessment", Answers(10))).Ok();

        (await caller.PutAsync("/assistant/plan", new { monthly = 5000, lumpSum = 1000, way = "stocks" })).Ok();
        (await caller.PostAsync("/assistant/purchases", new { bucket = "fi", amount = 700, on = "2026-12-20" })).Ok();

        var plan = (await caller.GetAsync("/assistant/plan")).Ok().Data;
        Assert.Equal(("growth", "120MinusAge"), (plan.Text("band"), plan.Text("ruleCode")));
        Assert.Equal((5000, 1000, "stocks"), (plan.Number("monthly"), plan.Number("lumpSum"), plan.Text("way")));
        var allocations = plan.GetProperty("allocations").EnumerateArray().ToDictionary(a => a.Text("bucket"));
        Assert.Equal(100, allocations.Values.Sum(a => a.Number("percent")));
        Assert.Equal("F1", allocations["core"].Text("top.code"));
        Assert.Equal("F3", allocations["sat"].Text("top.code"));
        Assert.Equal(700, allocations["fi"].Number("owned"));
        Assert.False(allocations["core"].Has("owned"));
        Assert.Contains((await caller.GetAsync("/money/savings")).Ok().Data.EnumerateArray(), a => a.Number("amount") == 700 && a.GetProperty("countsForEmergency").GetBoolean());
    }

    [Fact]
    public async Task Answering_again_keeps_the_amounts()
    {
        var caller = await SalariedAsync();
        await caller.PutAsync("/assistant/assessment", Answers(10));
        await caller.PutAsync("/assistant/plan", new { monthly = 5000 });

        await caller.PutAsync("/assistant/assessment", new { answers = new { n = "yes" } });

        var plan = (await caller.GetAsync("/assistant/plan")).Ok().Data;
        Assert.Equal(("shortHorizon", 5000), (plan.Text("ruleCode"), plan.Number("monthly")));
    }

    [Fact]
    public async Task Alternatives_respect_the_shariah_answer()
    {
        var caller = await SalariedAsync();
        await caller.PutAsync("/assistant/assessment", Answers(5));
        Assert.Equal(["F3"], Codes(await caller.GetAsync("/assistant/funds/sat")));

        await caller.PutAsync("/assistant/assessment", Answers(5, "all"));
        Assert.Equal(["F2", "F3"], Codes(await caller.GetAsync("/assistant/funds/sat")));
        Assert.Equal(["F4", "F5"], Codes(await caller.GetAsync("/assistant/funds/fi")));
        Assert.Empty(Codes(await caller.GetAsync("/assistant/funds/capital_preservation")));
        (await caller.GetAsync("/assistant/funds/stocks")).Expect(HttpStatusCode.NotFound);

        static IEnumerable<string> Codes(ApiReply reply) => reply.Ok().Data.EnumerateArray().Select(f => f.Text("code"));
    }

    [Fact]
    public async Task Decisions_keep_their_numbers()
    {
        var caller = await SignUpAsync();
        var id = (await caller.PostAsync("/assistant/decisions", new { tool = "loan", inputs = new { amount = 100000, rate = 14.5 } })).Ok().Data.Number("id");

        Assert.Equal(14.5m, (await caller.GetAsync("/assistant/decisions")).Ok().Data[0].Number("inputs.rate"));
        (await (await SignUpAsync()).DeleteAsync($"/assistant/decisions/{id}")).Expect(HttpStatusCode.NotFound);
        (await caller.DeleteAsync($"/assistant/decisions/{id}")).Ok();
        (await caller.PostAsync("/assistant/decisions", new { tool = "", inputs = new { a = 1 } })).Expect(HttpStatusCode.BadRequest);
    }
}
