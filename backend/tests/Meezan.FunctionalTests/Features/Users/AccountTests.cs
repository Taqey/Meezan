using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Meezan.FunctionalTests.Features.Users;

public sealed class AccountTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Details_are_changed_and_usual_income_carries_over_to_new_income_kind()
    {
        var caller = await SalariedAsync();
        (await caller.PutAsync("/money/setup", new { usualIncome = 3000 })).Ok();
        (await caller.PutAsync("/me", new { firstName = "Sara", lastName = "Ali", birthYear = 1990, gender = "female", incomeKinds = new[] { "daily" }, dependants = 2, hasSecondIncome = false })).Ok();

        var details = (await caller.GetAsync("/me")).Ok().Data.GetProperty("details");
        Assert.Equal("Sara", details.Text("firstName"));
        Assert.False(details.GetProperty("hasSecondIncome").GetBoolean());
        var setup = (await caller.GetAsync("/money/setup")).Ok().Data;
        Assert.Empty(setup.GetProperty("pending").EnumerateArray());
        Assert.Equal(3000, setup.Number("usualIncome"));
        Assert.True((await caller.GetAsync("/home")).Ok().Data.GetProperty("ready").GetBoolean());
    }

    [Fact]
    public async Task Settings_are_kept()
    {
        var caller = await SignUpAsync();
        Assert.Equal("ar", (await caller.GetAsync("/settings")).Ok().Data.Text("lang"));

        (await caller.PutAsync("/settings", new { lang = "en", theme = "dark", hideAmounts = true, notifyDueDates = false, notifyOverspend = true })).Ok();

        var settings = (await caller.GetAsync("/settings")).Ok().Data;
        Assert.Equal(("en", "dark"), (settings.Text("lang"), settings.Text("theme")));
        Assert.True(settings.GetProperty("hideAmounts").GetBoolean());
        (await caller.PutAsync("/settings", new { lang = "fr", theme = "dark" })).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Deleting_the_account_removes_every_row_of_it()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        (await caller.PutAsync("/money/setup", new { usualIncome = 9000 })).Ok();
        (await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, 50))).Ok();
        await using var context = TestDatabases.NewContext();
        var userId = (await context.Users.SingleAsync(u => u.Email == email)).Id;

        (await caller.DeleteAsync("/me", new { password = "wrong-one1" })).Expect(HttpStatusCode.BadRequest);
        (await caller.DeleteAsync("/me", new { password = Password })).Ok();

        Assert.False(await context.Users.AnyAsync(u => u.Id == userId));
        Assert.False(await context.Expenses.AnyAsync(e => e.UserId == userId));
        Assert.False(await context.MoneySetups.AnyAsync(e => e.UserId == userId));
        Assert.False(await context.RefreshTokens.AnyAsync(e => e.UserId == userId));
        (await Guest().PostAsync("/auth/login", new { email, password = Password })).Expect(HttpStatusCode.BadRequest);
        (await caller.GetAsync("/me")).Expect(HttpStatusCode.Unauthorized);
    }
}
