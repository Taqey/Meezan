using Meezan.FunctionalTests.Support;
using System.Net;

namespace Meezan.FunctionalTests.Features.Auth;

public sealed class GoogleLoginTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task A_new_person_gets_an_account_that_asks_for_the_details()
    {
        var (subject, email) = (NewId(), Gmail());
        var caller = Guest();
        var session = (await LoginAsync(caller, Token(subject, email))).Ok().Data.GetProperty("session");
        Assert.True(session.GetProperty("needsDetails").GetBoolean());

        caller.Use(session);
        (await caller.GetAsync("/home")).Expect(HttpStatusCode.Conflict);
        (await caller.PutAsync("/me", new { firstName = "منى", lastName = "أحمد", birthYear = 1997, gender = "female", incomeKinds = new[] { "salary" }, dependants = 0, acceptedTermsVersion = 1, acceptedPrivacyVersion = 1 })).Ok();
        (await caller.GetAsync("/home")).Ok();

        // Google's id decides, so a changed email still finds the same account.
        var again = (await LoginAsync(Guest(), Token(subject, Gmail()))).Ok().Data.GetProperty("session");
        Assert.False(again.Has("needsDetails"));
        var second = Guest();
        second.Use(again);
        Assert.Equal(email, (await second.GetAsync("/me")).Ok().Data.Text("email"));
    }

    [Fact]
    public async Task A_gmail_account_made_with_a_password_is_joined()
    {
        var email = Gmail();
        await SignUpAsync(email);

        Assert.False((await LoginAsync(Guest(), Token(NewId(), email))).Ok().Data.GetProperty("session").Has("needsDetails"));
        (await Guest().PostAsync("/auth/login", new { email, password = Password })).Ok();
    }

    [Fact]
    public async Task Another_provider_cannot_open_an_account_made_with_a_password()
    {
        var email = NewEmail();
        await SignUpAsync(email);

        (await LoginAsync(Guest(), Token(NewId(), email))).Expect(HttpStatusCode.BadRequest);
        (await LoginAsync(Guest(), GoogleTokens.Create(Now, NewId(), email, workspace: "example.test"))).Ok();
    }

    [Fact]
    public async Task An_unconfirmed_attempt_is_dropped_with_its_password()
    {
        var email = Gmail();
        (await Guest().PostAsync("/auth/register", Registration(email))).Ok();

        (await LoginAsync(Guest(), Token(NewId(), email))).Ok();
        (await Guest().PostAsync("/auth/login", new { email, password = Password })).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Tokens_that_google_did_not_give_to_this_app_are_refused()
    {
        var email = Gmail();
        string[] bad =
        [
            GoogleTokens.Create(Now, "1", email, isForged: true), GoogleTokens.Create(Now, "1", email, audience: "another-app"), GoogleTokens.Create(Now, "1", email, issuer: "https://evil.example"),
            GoogleTokens.Create(Now, "1", email, minutes: -5), GoogleTokens.Create(Now, "1", email, isConfirmed: false), "not-a-token",
        ];
        foreach (var token in bad) (await LoginAsync(Guest(), token)).Expect(HttpStatusCode.BadRequest);
        (await LoginAsync(Guest(), "")).Expect(HttpStatusCode.BadRequest);
    }

    private DateTime Now => Host.Time.GetUtcNow().UtcDateTime;

    private string Token(string subject, string email) => GoogleTokens.Create(Now, subject, email);

    private static string Gmail() => $"t{NewId()[..12]}@gmail.com";

    private static Task<ApiReply> LoginAsync(ApiCaller caller, string idToken) => caller.PostAsync("/auth/google", new { idToken });
}
