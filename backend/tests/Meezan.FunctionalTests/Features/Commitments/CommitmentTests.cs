using Meezan.FunctionalTests.Support;
using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.Commitments;

public sealed class CommitmentTests(ApiHost host) : ApiTest(host)
{
    private static object Phone(decimal amount = 1500, int left = 8) => new { type = "mobile", amount, everyMonths = 1, nextDue = "2027-01-01", dueDayKnown = true, paymentsLeft = left, alreadyReserved = 0 };

    [Fact]
    public async Task An_instalment_is_reserved_then_paid_then_taken_back()
    {
        var caller = await SalariedAsync();
        var id = await AddAsync(caller, Phone());
        Assert.Equal((9000, 1500), InHandAndReserved(await caller.GetAsync("/home")));

        Assert.Equal(7500, (await caller.PostAsync($"/money/commitments/{id}/payment")).Ok().Data.Number("inHand"));
        Assert.Equal(7500, (await caller.PostAsync($"/money/commitments/{id}/payment")).Ok().Data.Number("inHand"));
        var paid = await ItemAsync(caller);
        Assert.Equal((7, "2027-02-01"), (paid.Number("paymentsLeft"), paid.Text("nextDue")));
        Assert.True(paid.GetProperty("isPaidThisMonth").GetBoolean());
        Assert.Equal((7500, 0), InHandAndReserved(await caller.GetAsync("/home")));

        Assert.Equal(9000, (await caller.DeleteAsync($"/money/commitments/{id}/payment")).Ok().Data.Number("inHand"));
        Assert.Equal((8, "2027-01-01"), ((await ItemAsync(caller)).Number("paymentsLeft"), (await ItemAsync(caller)).Text("nextDue")));
        (await caller.DeleteAsync($"/money/commitments/{id}/payment")).Expect(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Fifteen_thousand_in_six_months_is_2500_a_month()
    {
        var caller = await SalariedAsync();
        await AddAsync(caller, new { type = "school", name = "مدرسة علي", amount = 15000, everyMonths = 6, nextDue = "2027-06-15", dueDayKnown = true, paymentsLeft = 3, alreadyReserved = 0 });

        var list = (await caller.GetAsync("/money/commitments")).Ok().Data;

        Assert.Equal(2500, list.Number("monthlyReserve"));
        Assert.Equal("مدرسة علي", list.GetProperty("items")[0].Text("name"));
        Assert.False(list.GetProperty("items")[0].Has("effectiveRate"));
    }

    [Fact]
    public async Task Something_paid_once_is_finished_after_it()
    {
        var caller = await SalariedAsync();
        var id = await AddAsync(caller, new { type = "eid", amount = 3000, everyMonths = 0, nextDue = "2027-03-20", dueDayKnown = false, alreadyReserved = 0 });
        Assert.Equal(1000, (await ItemAsync(caller)).Number("monthlyReserve"));

        (await caller.PostAsync($"/money/commitments/{id}/payment")).Ok();
        Assert.Equal(0, (await ItemAsync(caller)).Number("paymentsLeft"));
        (await caller.DeleteAsync($"/money/commitments/{id}/payment")).Ok();
        Assert.Equal(1, (await ItemAsync(caller)).Number("paymentsLeft"));
    }

    [Fact]
    public async Task A_gameya_pays_out_into_savings_and_the_payout_is_taken_back()
    {
        var caller = await SalariedAsync();
        var id = await AddAsync(caller, new { type = "gameya", amount = 2000, everyMonths = 1, nextDue = "2026-12-05", dueDayKnown = true, alreadyReserved = 0, gameya = new { startMonth = "2026-09-01", payout = 24000, payoutMonth = "2026-12-01" } });
        var item = await ItemAsync(caller);
        Assert.True(item.GetProperty("canReceivePayout").GetBoolean());
        Assert.Equal(16000, item.Number("owedAfterPayout"));

        var write = (await caller.PostAsync($"/money/commitments/{id}/payout")).Ok().Data;
        Assert.Equal(9000, write.Number("inHand"));
        Assert.Equal(24000, (await caller.GetAsync("/money/savings")).Ok().Data[0].Number("amount"));
        (await caller.PostAsync($"/money/commitments/{id}/payout")).Expect(HttpStatusCode.Conflict);

        (await caller.DeleteAsync($"/money/movements/{write.Number("id")}")).Ok();
        Assert.Equal(0, (await caller.GetAsync("/money/savings")).Ok().Data[0].Number("amount"));
        Assert.True((await ItemAsync(caller)).GetProperty("canReceivePayout").GetBoolean());
    }

    [Fact]
    public async Task Said_to_be_paid_while_adding_counts_as_this_months_payment()
    {
        var caller = await SalariedAsync();
        await AddAsync(caller, new { type = "gameya", amount = 2000, everyMonths = 1, nextDue = "2027-01-05", dueDayKnown = true, alreadyReserved = 0, paidThisMonth = true, gameya = new { startMonth = "2026-09-01", payout = 24000, payoutMonth = "2027-03-01" } });

        Assert.Equal((7000, 0), InHandAndReserved(await caller.GetAsync("/home")));
        Assert.Equal("2027-01-05", (await ItemAsync(caller)).Text("nextDue"));
    }

    [Fact]
    public async Task A_hidden_rate_is_found_and_a_costly_debt_becomes_the_next_step()
    {
        var caller = await SalariedAsync();
        await AddAsync(caller, new { type = "car", amount = 1500, everyMonths = 1, nextDue = "2027-01-20", dueDayKnown = true, paymentsLeft = 10, paymentsTotal = 12, cashPrice = 15000, alreadyReserved = 0 });
        await caller.PutAsync("/money/emergency", new { amount = 20000 });

        Assert.InRange((await ItemAsync(caller)).Number("effectiveRate"), 35, 36);
        var step = (await caller.GetAsync("/home")).Ok().Data.GetProperty("nextStep");
        Assert.Equal(("payHighDebt", "عربية"), (step.Text("code"), step.Text("name")));
        Assert.False(step.Has("amount"));
    }

    [Fact]
    public async Task The_month_is_a_list_that_keeps_what_is_done()
    {
        var caller = await SalariedAsync();
        var phone = await AddAsync(caller, Phone());
        var school = await AddAsync(caller, new { type = "school", amount = 15000, everyMonths = 12, nextDue = "2027-06-15", dueDayKnown = true, alreadyReserved = 0 });
        Assert.Equal(["pay False", "setAside False"], await TasksAsync());

        Assert.Equal(7500, (await caller.PostAsync($"/money/commitments/{phone}/payment")).Ok().Data.Number("inHand"));
        Assert.Equal(7500, (await caller.PostAsync($"/money/commitments/{school}/set-aside")).Ok().Data.Number("inHand"));
        (await caller.PostAsync($"/money/commitments/{school}/set-aside")).Ok();
        (await caller.PostAsync($"/money/commitments/{phone}/set-aside")).Expect(HttpStatusCode.Conflict);
        Assert.Equal(["pay True", "setAside True"], await TasksAsync());
        Assert.Equal(2500, (await caller.GetAsync("/home")).Ok().Data.Number("division.reserved"));
        Assert.True((await caller.GetAsync("/assistant")).Ok().Data.GetProperty("path")[2].GetProperty("isMonthDone").GetBoolean());

        (await caller.DeleteAsync($"/money/commitments/{school}/set-aside")).Ok();
        (await caller.DeleteAsync($"/money/commitments/{school}/set-aside")).Expect(HttpStatusCode.Conflict);
        (await caller.DeleteAsync($"/money/commitments/{phone}/payment")).Ok();
        Assert.Equal(["pay False", "setAside False"], await TasksAsync());

        async Task<IEnumerable<string>> TasksAsync() => (await caller.GetAsync("/home")).Ok().Data.GetProperty("division").GetProperty("tasks").EnumerateArray().Select(t => $"{t.Text("kind")} {t.GetProperty("isDone").GetBoolean()}");
    }

    [Fact]
    public async Task Only_a_card_can_be_paid_with_another_amount()
    {
        var caller = await SalariedAsync();
        var card = await AddAsync(caller, new { type = "creditCard", amount = 1000, everyMonths = 1, nextDue = "2026-12-28", dueDayKnown = true, yearlyRate = 30, alreadyReserved = 0 });
        var phone = await AddAsync(caller, Phone());

        (await caller.PostAsync($"/money/commitments/{phone}/payment", new { amount = 100 })).Expect(HttpStatusCode.BadRequest);
        Assert.Equal(7700, (await caller.PostAsync($"/money/commitments/{card}/payment", new { amount = 1300 })).Ok().Data.Number("inHand"));
        Assert.Equal(9000, (await caller.DeleteAsync($"/money/commitments/{card}/payment")).Ok().Data.Number("inHand"));
    }

    [Fact]
    public async Task A_removed_commitment_keeps_its_past_payment()
    {
        var caller = await SalariedAsync();
        var id = await AddAsync(caller, Phone());
        await caller.PostAsync($"/money/commitments/{id}/payment");

        (await caller.DeleteAsync($"/money/commitments/{id}")).Ok();

        Assert.Equal((7500, 0), InHandAndReserved(await caller.GetAsync("/home")));
        Assert.Equal(0, (await caller.GetAsync("/money/commitments")).Ok().Data.GetProperty("items").GetArrayLength());
        (await caller.DeleteAsync($"/money/commitments/{id}")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Another_users_commitment_is_not_found()
    {
        var id = await AddAsync(await SalariedAsync(), Phone());
        var stranger = await SalariedAsync();

        (await stranger.PutAsync($"/money/commitments/{id}", Phone())).Expect(HttpStatusCode.NotFound);
        (await stranger.PostAsync($"/money/commitments/{id}/payment")).Expect(HttpStatusCode.NotFound);
        (await stranger.PostAsync("/money/cover", new { from = "reserve", sourceId = id, amount = 1 })).Expect(HttpStatusCode.UnprocessableEntity);
    }

    [Theory]
    [InlineData("""{"type":"mobile","amount":0,"everyMonths":1,"nextDue":"2027-01-01"}""")]
    [InlineData("""{"type":"mobile","amount":10,"everyMonths":61,"nextDue":"2027-01-01"}""")]
    [InlineData("""{"type":"mobile","amount":10,"everyMonths":1,"nextDue":"2027-01-01","paymentsLeft":5,"paymentsTotal":4}""")]
    [InlineData("""{"type":"gameya","amount":2000,"everyMonths":1,"nextDue":"2027-01-01"}""")]
    [InlineData("""{"type":"gameya","amount":2000,"everyMonths":1,"nextDue":"2027-01-01","gameya":{"startMonth":"2026-09-01","payout":24000,"payoutMonth":"2028-01-01"}}""")]
    [InlineData("""{"type":"nothing","amount":10,"everyMonths":1,"nextDue":"2027-01-01"}""")]
    [InlineData("""{"type":"mobile","amount":10,"everyMonths":1}""")]
    public async Task Bad_commitments_are_refused(string body) =>
        (await (await SalariedAsync()).PostAsync("/money/commitments", JsonSerializer.Deserialize<JsonElement>(body))).Expect(HttpStatusCode.BadRequest);

    private static async Task<decimal> AddAsync(ApiCaller caller, object body) => (await caller.PostAsync("/money/commitments", body)).Ok().Data.Number("id");

    private static async Task<JsonElement> ItemAsync(ApiCaller caller) => (await caller.GetAsync("/money/commitments")).Ok().Data.GetProperty("items")[0];

    private static (decimal, decimal) InHandAndReserved(ApiReply home) => (home.Ok().Data.Number("inHand"), home.Data.Number("division.reserved"));
}
