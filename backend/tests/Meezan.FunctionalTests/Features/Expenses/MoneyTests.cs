using Meezan.FunctionalTests.Support;
using System.Net;

namespace Meezan.FunctionalTests.Features.Expenses;

public sealed class MoneyTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Setup_asks_for_one_number()
    {
        var caller = await SignUpAsync();
        Assert.Equal("income", (await caller.GetAsync("/money/setup")).Ok().Data.GetProperty("pending")[0].GetString());

        var saved = (await caller.PutAsync("/money/setup", new { usualIncome = 9000 })).Ok().Data;

        Assert.Equal(0, saved.GetProperty("pending").GetArrayLength());
        Assert.Equal(2700, saved.Number("extrasLimit"));
        // It feeds the plan. No money is in hand until it is recorded.
        var home = (await caller.GetAsync("/home")).Ok().Data;
        Assert.Equal(("recordIncome", 0), (home.Text("nextStep.code"), home.Number("inHand")));
        Assert.False(home.Has("division"));
    }

    [Fact]
    public async Task What_the_user_says_about_essentials_changes_only_when_they_say_so()
    {
        var caller = await SalariedAsync();
        Assert.True((await caller.GetAsync("/money/setup")).Ok().Data.GetProperty("essentialsEstimated").GetBoolean());

        var told = (await caller.PutAsync("/money/setup", new { essentials = 4000 })).Ok().Data;
        Assert.Equal((4000, 9000), (told.Number("essentials"), told.Number("usualIncome")));
        Assert.Equal((12000, 9000), ((await caller.GetAsync("/assistant/emergency")).Ok().Data.Number("target"), (await caller.GetAsync("/home")).Ok().Data.Number("inHand")));

        // Thirty days before this month, 200 a day: 6,000 a month.
        for (var day = 1; day <= 30; day++) (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 200, $"2026-11-{day:00}"))).Ok();
        var asked = (await caller.GetAsync("/money/setup")).Ok().Data;
        Assert.Equal((4000, 6000), (asked.Number("essentials"), asked.Number("essentialsSpent")));

        var kept = (await caller.PutAsync("/money/setup", new { keepEssentials = true })).Ok().Data;
        Assert.Equal(4000, kept.Number("essentials"));
        Assert.False(kept.Has("essentialsSpent"));
    }

    [Fact]
    public async Task Home_before_any_answer_asks_for_setup()
    {
        var home = (await (await SignUpAsync()).GetAsync("/home")).Ok().Data;

        Assert.False(home.GetProperty("ready").GetBoolean());
        Assert.Equal("setup", home.Text("nextStep.code"));
        Assert.Equal(0, home.Number("inHand"));
        Assert.False(home.Has("monthlyShortfall"));
    }

    [Fact]
    public async Task The_first_salary_opens_everything_and_stays_whole_until_something_is_spent()
    {
        var caller = await SignUpAsync();

        Assert.Equal(8000, (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "salary", amount = 8000, on = "2026-12-24" })).Ok().Data.Number("inHand"));

        var home = (await caller.GetAsync("/home")).Ok().Data;
        Assert.True(home.GetProperty("ready").GetBoolean());
        Assert.Equal(8000, home.Number("inHand"));
        Assert.Equal((0, 1600, 20, 6400), (home.Number("division.reserved"), home.Number("division.emergency.amount"), home.Number("division.emergency.percent"), home.Number("division.left")));
        Assert.Equal("underMonth", home.GetProperty("division").GetProperty("emergency").GetProperty("facts")[0].GetString());
        Assert.Equal(8000, (await caller.GetAsync("/money/setup")).Ok().Data.Number("usualIncome"));
        Assert.Equal(7700, (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 300))).Ok().Data.Number("inHand"));
    }

    [Fact]
    public async Task Six_thousand_minus_two_hundred_is_five_thousand_eight_hundred()
    {
        var caller = await SalariedAsync(6000);

        var write = (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 200))).Ok().Data;
        Assert.Equal(5800, write.Number("inHand"));
        Assert.False(write.Has("warning"));

        var home = (await caller.GetAsync("/home")).Ok().Data;
        Assert.Equal(5800, home.Number("inHand"));
        Assert.Equal(200, home.Number("limits.essentialsSpent"));
        Assert.Equal(200, home.GetProperty("recentExpenses")[0].Number("amount"));
        Assert.Equal(200, home.GetProperty("monthTrend")[0].GetDecimal());
    }

    [Fact]
    public async Task Passing_the_extras_limit_warns_and_still_saves()
    {
        var caller = await SalariedAsync(6000);
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 3000));
        Assert.False((await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 1800))).Ok().Data.Has("warning"));

        var warning = (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 200))).Ok().Data.GetProperty("warning");

        Assert.Equal("extrasOverLimit", warning.Text("code"));
        Assert.Equal((200, 1000, 1200), (warning.Number("over"), warning.Number("savingsExpected"), warning.Number("savingsTarget")));
        Assert.Equal("slowExtras", (await caller.GetAsync("/home")).Ok().Data.Text("nextStep.code"));
    }

    [Fact]
    public async Task The_same_expense_sent_twice_is_saved_once()
    {
        var caller = await SalariedAsync();
        var body = Expense(ReferenceRows.Coffee, 85, clientId: NewId());

        var first = (await caller.PostAsync("/money/expenses", body)).Ok().Data;
        var second = (await caller.PostAsync("/money/expenses", body)).Ok().Data;

        Assert.Equal(first.Number("id"), second.Number("id"));
        Assert.Equal(8915, second.Number("inHand"));
        Assert.Equal(1, (await caller.GetAsync("/money/expenses")).Ok().Data.Number("totalItems"));
    }

    [Fact]
    public async Task An_expense_is_changed_then_deleted()
    {
        var caller = await SalariedAsync();
        var id = (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 85))).Ok().Data.Number("id");

        Assert.Equal(8900, (await caller.PutAsync($"/money/expenses/{id}", Expense(ReferenceRows.Coffee, 100, note: " قهوة "))).Ok().Data.Number("inHand"));
        Assert.Equal("قهوة", (await caller.GetAsync("/money/expenses")).Ok().Data.GetProperty("items")[0].Text("note"));
        Assert.Equal(9000, (await caller.DeleteAsync($"/money/expenses/{id}")).Ok().Data.Number("inHand"));
        (await caller.DeleteAsync($"/money/expenses/{id}")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Another_users_rows_do_not_exist_for_you()
    {
        var (owner, stranger) = (await SalariedAsync(), await SalariedAsync());
        var id = (await owner.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 85))).Ok().Data.Number("id");

        (await stranger.PutAsync($"/money/expenses/{id}", Expense(ReferenceRows.Coffee, 1))).Expect(HttpStatusCode.NotFound);
        (await stranger.DeleteAsync($"/money/expenses/{id}")).Expect(HttpStatusCode.NotFound);
        Assert.Equal(0, (await stranger.GetAsync("/money/expenses")).Ok().Data.Number("totalItems"));
        Assert.Equal(1, (await owner.GetAsync("/money/expenses")).Ok().Data.Number("totalItems"));
    }

    [Theory]
    [InlineData(0, "2026-12-24")]
    [InlineData(-5, "2026-12-24")]
    [InlineData(5, "2026-12-25")]
    [InlineData(5, "1990-01-01")]
    public async Task Bad_expenses_are_refused(decimal amount, string on) =>
        (await (await SalariedAsync()).PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, amount, on))).Expect(HttpStatusCode.BadRequest);

    [Fact]
    public async Task An_expense_goes_on_an_item_not_on_a_group() =>
        (await (await SalariedAsync()).PostAsync("/money/expenses", Expense(ReferenceRows.Food, 10))).Expect(HttpStatusCode.BadRequest);

    [Fact]
    public async Task An_old_expense_changes_only_its_own_month()
    {
        var caller = await SalariedAsync();

        Assert.Equal(9000, (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 85, "2026-11-20"))).Ok().Data.Number("inHand"));

        var trend = (await caller.GetAsync("/home")).Ok().Data.GetProperty("monthTrend");
        Assert.Equal([85, 0], trend.EnumerateArray().Select(t => t.GetDecimal()));
    }

    [Fact]
    public async Task A_batch_is_saved_whole_and_a_retry_adds_nothing()
    {
        var caller = await SalariedAsync();
        var body = new { expenses = new[] { Expense(ReferenceRows.Coffee, 85, "2026-12-20"), Expense(ReferenceRows.Groceries, 300, "2026-12-21") } };

        Assert.Equal(8615, (await caller.PostAsync("/money/expenses/bulk", body)).Ok().Data.Number("inHand"));
        Assert.Equal(8615, (await caller.PostAsync("/money/expenses/bulk", body)).Ok().Data.Number("inHand"));

        (await caller.PostAsync("/money/expenses/bulk", new { expenses = new[] { Expense(ReferenceRows.Coffee, 1), Expense(999999, 1) } })).Expect(HttpStatusCode.BadRequest);
        (await caller.PostAsync("/money/expenses/bulk", new { expenses = Array.Empty<object>() })).Expect(HttpStatusCode.BadRequest);
        Assert.Equal(2, (await caller.GetAsync("/money/expenses")).Ok().Data.Number("totalItems"));
    }

    [Fact]
    public async Task The_list_is_filtered_by_day_and_group_and_never_longer_than_fifty()
    {
        var caller = await SalariedAsync();
        await caller.PostAsync("/money/expenses/bulk", new { expenses = Enumerable.Range(1, 60).Select(i => Expense(i % 2 == 0 ? ReferenceRows.Coffee : ReferenceRows.Groceries, i, $"2026-12-{i % 20 + 1:D2}")).ToArray() });

        var all = (await caller.GetAsync("/money/expenses?pageSize=50")).Ok();
        Assert.Equal(50, all.Data.GetProperty("items").GetArrayLength());
        Assert.True(all.Text.Length < 15 * 1024, $"{all.Text.Length} bytes");
        Assert.Equal(10, (await caller.GetAsync("/money/expenses?page=2")).Ok().Data.GetProperty("items").GetArrayLength());
        Assert.Equal(30, (await caller.GetAsync($"/money/expenses?categoryId={ReferenceRows.Food}")).Ok().Data.Number("totalItems"));
        Assert.Equal(6, (await caller.GetAsync("/money/expenses?from=2026-12-01&to=2026-12-02")).Ok().Data.Number("totalItems"));
        (await caller.GetAsync("/money/expenses?pageSize=51")).Expect(HttpStatusCode.BadRequest);
        (await caller.GetAsync("/money/expenses?from=2026-12-05&to=2026-12-02")).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Usual_items_are_only_what_the_user_records_with_the_average_paid()
    {
        var caller = await SalariedAsync();
        Assert.Empty((await caller.GetAsync("/money/expenses/usual")).Ok().Data.EnumerateArray());

        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 85, "2026-12-20"));
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 95, "2026-12-21"));
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Groceries, 700, "2026-12-22"));

        var usual = (await caller.GetAsync("/money/expenses/usual")).Ok().Data.EnumerateArray().Select(x => (x.Number("categoryId"), x.Number("averageAmount")));
        Assert.Equal([(ReferenceRows.Coffee, 90), (ReferenceRows.Groceries, 700)], usual);
    }

    [Fact]
    public async Task Categories_come_in_the_language_asked_for()
    {
        var caller = await SignUpAsync();
        Assert.Contains("سوبر ماركت", (await caller.GetAsync("/money/categories")).Ok().Text);
        caller.Language = "en";
        var text = (await caller.GetAsync("/money/categories")).Ok().Text;
        Assert.Contains("Groceries", text);
        Assert.DoesNotContain("null", text);
    }

    [Fact]
    public async Task A_new_salary_starts_a_month_and_sends_what_was_left_to_savings()
    {
        var caller = await SalariedAsync();
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 1000));
        Host.Time.GoTo(new(2027, 1, 2));
        await RefreshAsync(caller);

        var payment = (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "salary", amount = 9500, on = "2027-01-02", leftover = "savings" })).Ok().Data;

        Assert.Equal(9500, payment.Number("inHand"));
        var home = (await caller.GetAsync("/home")).Ok().Data;
        Assert.Equal("2027-01-02", home.Text("period.start"));
        Assert.Equal("2027-02-02", home.Text("period.expectedEnd"));

        Assert.Equal(8000, (await caller.DeleteAsync($"/money/payments/{payment.Number("id")}")).Ok().Data.Number("inHand"));
        Assert.Equal("2026-12-01", (await caller.GetAsync("/home")).Ok().Data.Text("period.start"));
    }

    [Fact]
    public async Task What_was_left_can_stay_in_hand()
    {
        var caller = await SalariedAsync();
        Host.Time.GoTo(new(2027, 1, 2));
        await RefreshAsync(caller);

        var payment = (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "salary", amount = 9500, on = "2027-01-02", leftover = "keep" })).Ok().Data;

        Assert.Equal(18500, payment.Number("inHand"));
    }

    [Fact]
    public async Task A_bonus_can_stay_or_go_to_savings_and_is_taken_back()
    {
        var caller = await SalariedAsync();
        Assert.Equal(9500, (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "bonus", amount = 500, on = "2026-12-20" })).Ok().Data.Number("inHand"));

        var saved = (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "bonus", amount = 700, on = "2026-12-24", destination = "savings" })).Ok().Data;
        Assert.Equal(9500, saved.Number("inHand"));

        Assert.Equal(9500, (await caller.DeleteAsync($"/money/payments/{saved.Number("id")}")).Ok().Data.Number("inHand"));
        (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "salary", amount = 700, on = "2026-12-24", destination = "savings" })).Expect(HttpStatusCode.BadRequest);
        (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "bonus", amount = 700, on = "2026-12-24", destination = "debt" })).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Only_the_latest_payment_is_undone_and_a_retry_adds_nothing()
    {
        var caller = await SalariedAsync();
        var body = new { clientId = NewId(), kind = "bonus", amount = 500, on = "2026-12-20" };
        var first = (await caller.PostAsync("/money/payments", body)).Ok().Data;
        Assert.Equal(first.GetRawText(), (await caller.PostAsync("/money/payments", body)).Ok().Data.GetRawText());
        await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "bonus", amount = 100, on = "2026-12-21" });

        (await caller.DeleteAsync($"/money/payments/{first.Number("id")}")).Expect(HttpStatusCode.Conflict);
        (await (await SalariedAsync()).DeleteAsync($"/money/payments/{first.Number("id")}")).Expect(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Daily_income_adds_up_in_the_calendar_month()
    {
        var caller = await SignUpAsync(null, "daily");
        (await caller.PutAsync("/money/setup", new { usualIncome = 6000 })).Ok();
        await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "daily", amount = 300, on = "2026-12-23" });

        Assert.Equal(550, (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "daily", amount = 250, on = "2026-12-24" })).Ok().Data.Number("inHand"));
        Assert.Equal("calendar", (await caller.GetAsync("/home")).Ok().Data.Text("period.startedBy"));
    }

    [Fact]
    public async Task Income_sources_are_replaced_as_a_list()
    {
        var caller = await SalariedAsync();
        (await caller.PutAsync("/money/income-sources", new object[] { new { kind = "salary", usualAmount = 8000 }, new { kind = "freelance", usualAmount = 2000 } })).Ok();

        var sources = (await caller.GetAsync("/money/income-sources")).Ok().Data;
        Assert.Equal(2, sources.GetArrayLength());
        Assert.Equal(10000, (await caller.GetAsync("/money/setup")).Ok().Data.Number("usualIncome"));
        (await caller.PutAsync("/money/income-sources", new object[] { new { kind = "daily", usualAmount = -1 } })).Expect(HttpStatusCode.BadRequest);
        (await caller.PutAsync("/money/income-sources", Array.Empty<object>())).Expect(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("freelance", "job")]
    [InlineData("business", "ownerDraw")]
    public async Task Nobody_without_a_salary_sees_money_before_recording_it(string income, string payment)
    {
        var caller = await SignUpAsync(null, income);
        (await caller.PutAsync("/money/setup", new { usualIncome = 6000 })).Ok();

        var home = (await caller.GetAsync("/home")).Ok().Data;
        Assert.Equal((0, "recordIncome"), (home.Number("inHand"), home.Text("nextStep.code")));
        Assert.Equal((0, 0, 0), (home.Number("limits.extrasLimit"), home.Number("limits.savingsTarget"), home.Number("limits.savingsExpected")));
        Assert.False((await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 100))).Ok().Data.Has("warning"));

        Host.Time.GoTo(new(2026, 12, 26));
        await RefreshAsync(caller);
        var paid = (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = payment, amount = 4000, on = "2026-12-26", leftover = "keep" })).Ok().Data;
        Assert.Equal(4000, paid.Number("inHand"));
    }

    [Fact]
    public async Task What_a_freelancer_really_has_left_is_still_carried()
    {
        var caller = await SignUpAsync(null, "freelance");
        (await caller.PutAsync("/money/setup", new { usualIncome = 6000 })).Ok();
        await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "job", amount = 1000, on = "2026-12-20" });

        Assert.Equal(5000, (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "job", amount = 4000, on = "2026-12-24", leftover = "keep" })).Ok().Data.Number("inHand"));
    }

    [Fact]
    public async Task Copies_of_one_request_at_the_same_moment_get_the_same_answer()
    {
        var caller = await SalariedAsync();
        var bodies = new Dictionary<string, object>
        {
            ["/money/expenses"] = Expense(ReferenceRows.Coffee, 100),
            ["/money/expenses/bulk"] = new { expenses = new[] { Expense(ReferenceRows.Coffee, 10), Expense(ReferenceRows.Groceries, 20) } },
            ["/money/payments"] = new { clientId = NewId(), kind = "bonus", amount = 500, on = "2026-12-24" },
        };

        foreach (var (path, body) in bodies)
        {
            var replies = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => caller.PostAsync(path, body)));
            Assert.Single(replies.Select(r => r.Ok().Data.GetRawText()).Distinct());
        }

        Assert.Equal(3, (await caller.GetAsync("/money/expenses")).Ok().Data.Number("totalItems"));
        Assert.Equal(9370, (await caller.GetAsync("/home")).Ok().Data.Number("inHand"));
    }

    [Fact]
    public async Task Copies_of_a_salary_start_one_month()
    {
        var caller = await SalariedAsync();
        var body = new { clientId = NewId(), kind = "salary", amount = 9500, on = "2026-12-24", leftover = "savings" };

        var replies = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => caller.PostAsync("/money/payments", body)));

        Assert.All(replies, r => Assert.Equal(9500, r.Ok().Data.Number("inHand")));
        Assert.Equal(9000, (await caller.GetAsync("/money/savings")).Ok().Data[0].Number("amount"));
    }

    private static async Task RefreshAsync(ApiCaller caller) => caller.Use((await caller.PostAsync("/auth/refresh", new { refreshToken = caller.RefreshToken })).Ok().Data);
}
