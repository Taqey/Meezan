using Meezan.FunctionalTests.Support;
using System.Net;

namespace Meezan.FunctionalTests.Features.Savings;

public sealed class SavingsTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Savings_are_added_changed_and_removed()
    {
        var caller = await SalariedAsync();
        var id = (await caller.PostAsync("/money/savings", new { kind = "certificate", amount = 50000, place = "bank", maturesOn = "2027-05-01" })).Ok().Data.Number("id");
        await caller.PostAsync("/money/savings", new { kind = "funds", amount = 700, place = "moneyMarket" });

        (await caller.PutAsync($"/money/savings/{id}", new { kind = "certificate", amount = 60000 })).Ok();

        var list = (await caller.GetAsync("/money/savings")).Ok().Data;
        Assert.Equal(60000, list[0].Number("amount"));
        Assert.False(list[0].Has("place"));

        (await (await SalariedAsync()).DeleteAsync($"/money/savings/{id}")).Expect(HttpStatusCode.NotFound);
        (await caller.DeleteAsync($"/money/savings/{id}")).Ok();
        Assert.Equal(1, (await caller.GetAsync("/money/savings")).Ok().Data.GetArrayLength());
        (await caller.PostAsync("/money/savings", new { kind = "cash", amount = -1 })).Expect(HttpStatusCode.BadRequest);
        (await caller.PostAsync("/money/savings", new { kind = "cash", amount = 1, place = "under the bed" })).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task A_transfer_leaves_the_hand_and_comes_back_when_undone()
    {
        var caller = await SalariedAsync();
        Assert.Equal("fillEmergency", (await caller.GetAsync("/home")).Ok().Data.Text("nextStep.code"));

        var write = (await caller.PostAsync("/money/emergency/transfer", new { amount = 1800 })).Ok().Data;

        Assert.Equal(7200, write.Number("inHand"));
        Assert.Equal(1800, (await caller.GetAsync("/assistant/emergency")).Ok().Data.Number("saved"));
        Assert.Equal(0, (await caller.GetAsync("/money/savings")).Ok().Data.GetArrayLength());
        Assert.NotEqual("fillEmergency", (await caller.GetAsync("/home")).Ok().Data.Text("nextStep.code"));

        (await (await SalariedAsync()).DeleteAsync($"/money/movements/{write.Number("id")}")).Expect(HttpStatusCode.NotFound);
        Assert.Equal(9000, (await caller.DeleteAsync($"/money/movements/{write.Number("id")}")).Ok().Data.Number("inHand"));
        (await caller.PostAsync("/money/emergency/transfer", new { amount = 0 })).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task An_overspend_is_covered_from_savings()
    {
        var caller = await SalariedAsync();
        var id = (await caller.PostAsync("/money/savings", new { kind = "cash", amount = 1000 })).Ok().Data.Number("id");
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 9500));
        Assert.Equal("coverOverspend", (await caller.GetAsync("/home")).Ok().Data.Text("nextStep.code"));

        (await caller.PostAsync("/money/cover", new { from = "savings", sourceId = id, amount = 1001 })).Expect(HttpStatusCode.UnprocessableEntity);
        var write = (await caller.PostAsync("/money/cover", new { from = "savings", sourceId = id, amount = 500 })).Ok().Data;

        Assert.Equal(0, write.Number("inHand"));
        Assert.Equal(500, (await caller.GetAsync("/money/savings")).Ok().Data[0].Number("amount"));
        Assert.Equal(-500, (await caller.DeleteAsync($"/money/movements/{write.Number("id")}")).Ok().Data.Number("inHand"));
    }

    [Fact]
    public async Task The_emergency_fund_has_its_own_balance()
    {
        var caller = await SalariedAsync();
        var cash = (await caller.PostAsync("/money/savings", new { kind = "cash", amount = 5000 })).Ok().Data.Number("id");
        Assert.Equal(0, await FundAsync());

        (await caller.PutAsync("/money/emergency", new { amount = 1000 })).Ok();
        var move = (await caller.PostAsync("/money/emergency/move", new { way = "in", savingsId = cash, amount = 2000 })).Ok().Data;
        Assert.Equal((9000, 3000, 3000), (move.Number("inHand"), await FundAsync(), await CashAsync()));
        (await caller.PostAsync("/money/emergency/move", new { way = "in", savingsId = cash, amount = 3001 })).Expect(HttpStatusCode.UnprocessableEntity);
        (await caller.PostAsync("/money/emergency/move", new { way = "out", amount = 500 })).Ok();
        Assert.Equal((2500, 3500), (await FundAsync(), await CashAsync()));

        var used = (await caller.PostAsync("/money/cover", new { from = "emergency", amount = 700 })).Ok().Data;
        (await caller.PostAsync("/money/cover", new { from = "emergency", amount = 1801 })).Expect(HttpStatusCode.UnprocessableEntity);
        var home = (await caller.GetAsync("/home")).Ok().Data;
        Assert.Equal((9700, 9000, 0, 700), (home.Number("inHand"), home.Number("limits.income"), home.Number("division.emergency.amount"), home.Number("division.emergency.taken")));
        Assert.Equal(1, (await caller.GetAsync("/assistant/emergency")).Ok().Data.Number("refillMonths"));

        (await caller.DeleteAsync($"/money/movements/{used.Number("id")}")).Ok();
        (await caller.DeleteAsync($"/money/movements/{move.Number("id")}")).Ok();
        Assert.Equal((500, 5500), (await FundAsync(), await CashAsync()));

        async Task<decimal> FundAsync() => (await caller.GetAsync("/assistant/emergency")).Ok().Data.Number("saved");
        async Task<decimal> CashAsync() => (await caller.GetAsync("/money/savings")).Ok().Data[0].Number("amount");
    }

    [Fact]
    public async Task A_loan_is_not_income_and_waits_for_its_own_month()
    {
        var caller = await SalariedAsync();

        var write = (await caller.PostAsync("/money/cover", new { from = "borrow", amount = 6000, debt = new { type = "loan", amount = 1100, everyMonths = 1, nextDue = "2027-01-20", dueDayKnown = true, paymentsLeft = 6, paymentsTotal = 6, cashPrice = 6000, alreadyReserved = 0 } })).Ok().Data;

        var home = (await caller.GetAsync("/home")).Ok().Data;
        Assert.Equal((15000, 9000, "2026-12-01"), (home.Number("inHand"), home.Number("limits.income"), home.Text("period.start")));
        Assert.Equal(0, home.GetProperty("division").GetProperty("tasks").GetArrayLength());
        Assert.True((await caller.GetAsync("/money/commitments")).Ok().Data.GetProperty("items")[0].Number("effectiveRate") > 30);
        Assert.Equal(9000, (await caller.DeleteAsync($"/money/movements/{write.Number("id")}")).Ok().Data.Number("inHand"));
        Assert.Equal(0, (await caller.GetAsync("/money/commitments")).Ok().Data.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Borrowing_is_a_debt_that_a_payment_can_reduce()
    {
        var caller = await SalariedAsync();
        var write = (await caller.PostAsync("/money/cover", new { from = "borrow", amount = 400 })).Ok().Data;
        Assert.Equal(9400, write.Number("inHand"));

        var payment = (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "other", amount = 150, on = "2026-12-24", destination = "debt" })).Ok().Data;
        Assert.Equal(9400, payment.Number("inHand"));
        Assert.Equal(250, (await DebtAsync()).Number("amount"));
        (await caller.DeleteAsync($"/money/movements/{write.Number("id")}")).Expect(HttpStatusCode.Conflict);

        (await caller.DeleteAsync($"/money/payments/{payment.Number("id")}")).Ok();
        Assert.Equal(400, (await DebtAsync()).Number("amount"));
        Assert.Equal(9000, (await caller.DeleteAsync($"/money/movements/{write.Number("id")}")).Ok().Data.Number("inHand"));

        async Task<System.Text.Json.JsonElement> DebtAsync() => (await caller.GetAsync("/money/commitments")).Ok().Data.GetProperty("items")[0];
    }

    [Fact]
    public async Task The_reserve_of_earlier_months_can_be_used_and_raises_the_next_ones()
    {
        var caller = await SalariedAsync();
        var id = (await caller.PostAsync("/money/commitments", new { type = "school", amount = 15000, everyMonths = 6, nextDue = "2027-06-15", dueDayKnown = true, paymentsLeft = 3, alreadyReserved = 3000 })).Ok().Data.Number("id");

        (await caller.PostAsync("/money/cover", new { from = "reserve", sourceId = id, amount = 3001 })).Expect(HttpStatusCode.UnprocessableEntity);
        var write = (await caller.PostAsync("/money/cover", new { from = "reserve", sourceId = id, amount = 3000 })).Ok().Data;

        Assert.Equal(12000, write.Number("inHand"));
        Assert.Equal(2500, (await caller.GetAsync("/money/commitments")).Ok().Data.Number("monthlyReserve"));
        (await caller.DeleteAsync($"/money/movements/{write.Number("id")}")).Ok();
        Assert.Equal(2000, (await caller.GetAsync("/money/commitments")).Ok().Data.Number("monthlyReserve"));
    }

    [Fact]
    public async Task Closing_the_month_moves_what_is_left_once()
    {
        var caller = await SalariedAsync();
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 2000));
        await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "bonus", amount = 500, on = "2026-12-20" });

        var month = (await caller.GetAsync("/money/month")).Ok().Data;
        Assert.Equal((9000, 500, 2000, 7500), (month.Number("received"), month.Number("extraIncome"), month.Number("essentials"), month.Number("left")));
        Assert.False(month.GetProperty("isClosed").GetBoolean());

        Assert.Equal(0, (await caller.PostAsync("/money/month/close")).Ok().Data.Number("inHand"));
        month = (await caller.GetAsync("/money/month")).Ok().Data;
        Assert.True(month.GetProperty("isClosed").GetBoolean());
        Assert.Equal(7500, month.Number("movedToSavings"));
        (await caller.PostAsync("/money/month/close")).Expect(HttpStatusCode.Conflict);
    }
}
