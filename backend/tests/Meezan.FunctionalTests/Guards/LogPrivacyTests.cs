using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Meezan.FunctionalTests.Guards;

public sealed class LogPrivacyTests(ApiHost host) : ApiTest(host)
{
    private const decimal Amount = 7314.29m;

    [Fact]
    public async Task No_line_tells_who_the_user_is_or_what_they_have()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        var userId = await UserIdAsync(email);
        await caller.PutAsync("/money/setup", new { usualIncome = Amount, payday = new { fromDay = 1, toDay = 5 }, essentials = 3000, noCommitments = true, savingsDone = true });
        await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "salary", amount = Amount, on = "2026-12-01" });
        var expense = Expense(ReferenceRows.Coffee, Amount);
        await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => caller.PostAsync("/money/expenses", expense)));
        foreach (var path in new[] { "/home", "/me", "/settings", "/assistant", "/notices", "/favourites", "/money/expenses", "/money/stats", "/nowhere" }) await caller.GetAsync(path);
        await caller.PostAsync("/auth/login", new { email, password = "wrong-one1" });
        await caller.PostAsync("/money/expenses", Expense(ReferenceRows.Coffee, -1));
        var (access, refresh) = (caller.AccessToken!, caller.RefreshToken!);
        await caller.PostAsync("/auth/refresh", new { refreshToken = refresh });

        AssertNone(userId, email, email.ToUpperInvariant(), access, refresh, Password, "7314");
    }

    [Fact]
    public async Task A_crash_is_logged_without_the_values_that_caused_it()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        var userId = await UserIdAsync(email);
        await using var context = TestDatabases.NewContext();
        // A constraint takes no parameters; the id is our own, made a moment ago.
#pragma warning disable EF1002
        await context.Database.ExecuteSqlRawAsync($"ALTER TABLE app.Favourites WITH NOCHECK ADD CONSTRAINT CK_Test_Refuse CHECK (UserId <> N'{userId}')");
#pragma warning restore EF1002
        try
        {
            var reply = (await caller.PostAsync("/favourites", new { kind = "stock", code = "AAA0" })).Expect(HttpStatusCode.InternalServerError);
            Assert.Contains(Host.Logs.Lines, line => line.Contains(reply.Body.Text("traceId")) && line.Contains("SqlException number 547"));
        }
        finally
        {
            await context.Database.ExecuteSqlRawAsync("ALTER TABLE app.Favourites DROP CONSTRAINT CK_Test_Refuse");
        }

        AssertNone(userId, email);
    }

    private static async Task<string> UserIdAsync(string email)
    {
        await using var context = TestDatabases.NewContext();
        return (await context.Users.SingleAsync(u => u.Email == email)).Id;
    }

    private void AssertNone(params string[] secrets)
    {
        Assert.NotEmpty(Host.Logs.Lines);
        Assert.Empty(Host.Logs.Lines.Where(line => secrets.Any(s => line.Contains(s, StringComparison.OrdinalIgnoreCase))).Select(line => line[..Math.Min(300, line.Length)]));
    }
}
