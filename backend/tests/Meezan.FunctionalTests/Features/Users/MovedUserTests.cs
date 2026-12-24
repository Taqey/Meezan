using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Enums.Platform;
using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Features.Users;

/// <summary>An account moved from the old site: it can sign in, but nobody asked it for a birth year, a gender or the terms.</summary>
public sealed class MovedUserTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task Signing_in_and_refreshing_work_and_say_what_is_missing()
    {
        var email = await MovedAsync();
        var guest = Guest();

        var session = (await guest.PostAsync("/auth/login", new { email, password = Password })).Ok().Data.GetProperty("session");
        var next = (await guest.PostAsync("/auth/refresh", new { refreshToken = session.GetProperty("refreshToken").GetString() })).Ok().Data;
        guest.Use(next);
        var me = (await guest.GetAsync("/me")).Ok().Data;

        Assert.All([session, next, me], answer => Assert.True(answer.GetProperty("needsDetails").GetBoolean()));
        Assert.Equal(email, me.GetProperty("email").GetString());
        Assert.False(me.TryGetProperty("details", out _));
    }

    [Theory]
    [InlineData("/home")]
    [InlineData("/money/setup")]
    [InlineData("/money/expenses?from=2026-12-01&to=2026-12-31")]
    [InlineData("/money/commitments")]
    [InlineData("/money/savings")]
    [InlineData("/money/month")]
    [InlineData("/assistant")]
    [InlineData("/assistant/plan")]
    [InlineData("/portfolio/picks")]
    [InlineData("/favourites")]
    [InlineData("/settings")]
    [InlineData("/me/export?parts=profile")]
    public async Task Personal_pages_ask_for_the_details_first(string path)
    {
        var reply = (await SignInMovedAsync()).GetAsync(path);
        AssertRefused(await reply);
    }

    [Fact]
    public async Task Writes_are_refused_too_and_public_pages_stay_open()
    {
        var user = await SignInMovedAsync();
        AssertRefused(await user.PostAsync("/money/expenses", Expense(1, 10)));
        AssertRefused(await user.PutAsync("/settings", new { lang = "ar", theme = "system", hideAmounts = false }));
        (await user.GetAsync("/market/indices")).Ok();
        (await user.GetAsync("/legal/terms")).Ok();
        (await Guest().GetAsync("/home")).Expect(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Completing_the_details_opens_the_account()
    {
        var email = await MovedAsync(IncomeKind.Freelance);
        var user = await SignInAsync(email);
        AssertRefused(await user.GetAsync("/home"));

        (await user.PutAsync("/me", Details(terms: 1, privacy: 1))).Ok();

        (await user.GetAsync("/home")).Ok();
        (await user.GetAsync("/assistant")).Ok();
        Assert.Equal("ar", (await user.GetAsync("/settings")).Ok().Data.GetProperty("lang").GetString());
        var me = (await user.GetAsync("/me")).Ok().Data;
        Assert.False(me.TryGetProperty("needsDetails", out _));
        Assert.Equal(("Mona", "salary"), (me.GetProperty("details").GetProperty("firstName").GetString(), me.GetProperty("details").GetProperty("incomeKinds")[0].GetString()));
        Assert.False((await SignInReplyAsync(email)).TryGetProperty("needsDetails", out _));

        await using var context = TestDatabases.NewContext();
        var accepted = await (from acceptance in context.LegalAcceptances
                              join document in context.LegalDocuments on acceptance.LegalDocumentId equals document.Id
                              where acceptance.UserId == context.Users.Single(u => u.Email == email).Id
                              select document.Kind).ToListAsync();
        Assert.Equal([LegalKind.Terms, LegalKind.Privacy], accepted.Order());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(1, null)]
    [InlineData(1, 99)]
    public async Task The_current_terms_and_privacy_must_be_accepted(int? terms, int? privacy)
    {
        var user = await SignInMovedAsync();
        var reply = (await user.PutAsync("/me", Details(terms, privacy))).Expect(HttpStatusCode.BadRequest);
        Assert.Equal("termsRequired", reply.Body.GetProperty("code").GetString());
        Assert.True((await user.GetAsync("/me")).Ok().Data.GetProperty("needsDetails").GetBoolean());
    }

    [Fact]
    public async Task Two_copies_of_the_same_answer_both_succeed()
    {
        var user = await SignInMovedAsync();
        var replies = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => user.PutAsync("/me", Details(1, 1))));
        Assert.All(replies, reply => reply.Ok());
    }

    [Fact]
    public async Task Someone_who_registered_edits_without_accepting_again_and_a_moved_user_can_leave()
    {
        (await (await SignUpAsync()).PutAsync("/me", Details(null, null))).Ok();
        (await (await SignInMovedAsync()).DeleteAsync("/me", new { password = Password })).Ok();
    }

    private static object Details(int? terms, int? privacy) => new
    {
        firstName = "Mona",
        lastName = "Ahmed",
        birthYear = 1995,
        gender = "female",
        incomeKinds = new[] { "salary" },
        dependants = 0,
        hasSecondIncome = (bool?)null,
        acceptedTermsVersion = terms,
        acceptedPrivacyVersion = privacy,
    };

    private static void AssertRefused(ApiReply reply) => Assert.Equal("detailsRequired", reply.Expect(HttpStatusCode.Conflict).Body.GetProperty("code").GetString());

    private async Task<ApiCaller> SignInMovedAsync() => await SignInAsync(await MovedAsync());

    private async Task<ApiCaller> SignInAsync(string email)
    {
        var caller = Guest();
        caller.Use(await SignInReplyAsync(email));
        return caller;
    }

    private async Task<JsonElement> SignInReplyAsync(string email) => (await Guest().PostAsync("/auth/login", new { email, password = Password })).Ok().Data.GetProperty("session");

    /// <summary>What backend/tools/Meezan.Migrate leaves: the account, and at most the kinds of income it had written down.</summary>
    private async Task<string> MovedAsync(params IncomeKind[] kinds)
    {
        var email = NewEmail();
        await SignUpAsync(email);
        await using var context = TestDatabases.NewContext();
        var id = (await context.Users.SingleAsync(u => u.Email == email)).Id;
        await context.PersonalDetails.Where(d => d.UserId == id).ExecuteDeleteAsync();
        await context.LegalAcceptances.Where(a => a.UserId == id).ExecuteDeleteAsync();
        await context.UserSettings.Where(s => s.UserId == id).ExecuteDeleteAsync();
        await context.IncomeSources.Where(s => s.UserId == id).ExecuteDeleteAsync();
        foreach (var kind in kinds) context.Add(IncomeSource.Create(id, kind, DateTime.UtcNow));
        await context.SaveChangesAsync();
        return email;
    }
}
