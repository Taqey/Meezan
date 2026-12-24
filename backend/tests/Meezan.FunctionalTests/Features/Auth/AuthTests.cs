using Meezan.FunctionalTests.Support;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Meezan.FunctionalTests.Features.Auth;

public sealed class AuthTests(ApiHost host) : ApiTest(host)
{
    [Fact]
    public async Task A_new_account_needs_the_emailed_code_before_its_first_session()
    {
        var (caller, email) = (Guest(), NewEmail());
        (await caller.PostAsync("/auth/register", Registration(email))).Ok();

        var login = (await caller.PostAsync("/auth/login", new { email, password = Password })).Ok().Data;
        Assert.True(login.GetProperty("emailUnverified").GetBoolean());
        Assert.False(login.Has("session"));

        caller.Use((await caller.PostAsync("/auth/verify-email", new { email, code = CodeSentTo(email) })).Ok().Data);
        Assert.Equal(email, (await caller.GetAsync("/me")).Ok().Data.Text("email"));
    }

    [Fact]
    public async Task A_wrong_code_is_refused_and_a_used_one_does_not_sign_in_again()
    {
        var (caller, email) = (Guest(), NewEmail());
        (await caller.PostAsync("/auth/register", Registration(email))).Ok();
        var code = CodeSentTo(email);
        var wrong = code == "000000" ? "000001" : "000000";

        (await caller.PostAsync("/auth/verify-email", new { email, code = wrong })).Expect(HttpStatusCode.BadRequest);
        (await caller.PostAsync("/auth/verify-email", new { email, code })).Ok();
        (await caller.PostAsync("/auth/verify-email", new { email, code })).Expect(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Signing_up_with_a_used_email_answers_the_same_and_tells_its_owner()
    {
        var email = NewEmail();
        await SignUpAsync(email);

        var fresh = (await Guest().PostAsync("/auth/register", Registration(NewEmail()))).Ok();
        var used = (await Guest().PostAsync("/auth/register", Registration(email))).Ok();

        Assert.Equal(fresh.Message, used.Message);
        Assert.Contains("عندك حساب فعلاً", LastEmailTo(email));
    }

    [Fact]
    public async Task An_account_nobody_confirmed_does_not_keep_its_password()
    {
        var (caller, email) = (Guest(), NewEmail());
        (await caller.PostAsync("/auth/register", Registration(email))).Ok();
        var second = new Dictionary<string, object?>(Registration(email).GetType().GetProperties().ToDictionary(p => p.Name, p => p.GetValue(Registration(email)))) { ["password"] = "another2" };
        (await caller.PostAsync("/auth/register", second)).Ok();
        (await caller.PostAsync("/auth/verify-email", new { email, code = CodeSentTo(email) })).Ok();

        (await caller.PostAsync("/auth/login", new { email, password = Password })).Expect(HttpStatusCode.BadRequest);
        (await caller.PostAsync("/auth/login", new { email, password = "another2" })).Ok();
    }

    [Theory]
    [InlineData("password", "short1")]
    [InlineData("password", "NOLOWER123")]
    [InlineData("password", "nodigitshere")]
    [InlineData("email", "not-an-email")]
    [InlineData("firstName", "")]
    [InlineData("birthYear", 2015)]
    [InlineData("dependants", -1)]
    [InlineData("acceptedTermsVersion", 9)]
    [InlineData("gender", "x")]
    public async Task Bad_registrations_are_refused(string field, object value)
    {
        var good = Registration(NewEmail());
        var body = good.GetType().GetProperties().ToDictionary(p => p.Name, p => p.GetValue(good));
        body[field] = value;

        var reply = (await Guest().PostAsync("/auth/register", body)).Expect(HttpStatusCode.BadRequest);

        Assert.NotEmpty(reply.Message);
        Assert.NotEmpty(reply.Body.Text("traceId"));
    }

    [Fact]
    public async Task Unknown_emails_and_wrong_passwords_get_the_same_answer()
    {
        var email = NewEmail();
        await SignUpAsync(email);

        var unknown = (await Guest().PostAsync("/auth/login", new { email = NewEmail(), password = Password })).Expect(HttpStatusCode.BadRequest);
        var wrong = (await Guest().PostAsync("/auth/login", new { email, password = "wrong-one1" })).Expect(HttpStatusCode.BadRequest);

        Assert.Equal(unknown.Message, wrong.Message);
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account_even_for_the_right_one()
    {
        var email = NewEmail();
        await SignUpAsync(email);
        for (var i = 0; i < 4; i++) (await Guest().PostAsync("/auth/login", new { email, password = "wrong-one1" })).Expect(HttpStatusCode.BadRequest);

        (await Guest().PostAsync("/auth/login", new { email, password = "wrong-one1" })).Expect(HttpStatusCode.TooManyRequests);
        (await Guest().PostAsync("/auth/login", new { email, password = Password })).Expect(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task A_refresh_token_works_once_and_reuse_ends_the_whole_session()
    {
        var caller = await SignUpAsync();
        var first = caller.RefreshToken;
        caller.Use((await caller.PostAsync("/auth/refresh", new { refreshToken = first })).Ok().Data);
        (await caller.GetAsync("/me")).Ok();

        (await Guest().PostAsync("/auth/refresh", new { refreshToken = first })).Expect(HttpStatusCode.Unauthorized);
        (await caller.PostAsync("/auth/refresh", new { refreshToken = caller.RefreshToken })).Expect(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task An_access_token_expires()
    {
        var caller = await SignUpAsync();
        Host.Time.Advance(TimeSpan.FromMinutes(16));

        (await caller.GetAsync("/me")).Expect(HttpStatusCode.Unauthorized);
        caller.Use((await caller.PostAsync("/auth/refresh", new { refreshToken = caller.RefreshToken })).Ok().Data);
        (await caller.GetAsync("/me")).Ok();
    }

    [Fact]
    public async Task Signing_out_ends_the_refresh_token()
    {
        var caller = await SignUpAsync();
        (await caller.PostAsync("/auth/logout", new { refreshToken = caller.RefreshToken })).Ok();
        (await caller.PostAsync("/auth/refresh", new { refreshToken = caller.RefreshToken })).Expect(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task A_forgotten_password_is_replaced_and_other_sessions_end()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        var known = (await Guest().PostAsync("/auth/forgot", new { email })).Ok();
        var unknown = (await Guest().PostAsync("/auth/forgot", new { email = NewEmail() })).Ok();
        Assert.Equal(known.Message, unknown.Message);

        var resetToken = (await Guest().PostAsync("/auth/reset/verify", new { email, code = CodeSentTo(email) })).Ok().Data.Text("resetToken");
        Assert.True((await Guest().PostAsync("/auth/reset", new { email, resetToken, password = "brand-new1" })).Ok().Data.Has("accessToken"));

        (await caller.PostAsync("/auth/refresh", new { refreshToken = caller.RefreshToken })).Expect(HttpStatusCode.Unauthorized);
        (await Guest().PostAsync("/auth/reset", new { email, resetToken, password = "brand-new2" })).Expect(HttpStatusCode.BadRequest);
        (await Guest().PostAsync("/auth/login", new { email, password = "brand-new1" })).Ok();
    }

    [Fact]
    public async Task Changing_the_password_keeps_only_this_session()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        var other = Guest();
        other.Use((await other.PostAsync("/auth/login", new { email, password = Password })).Ok().Data.GetProperty("session"));

        (await caller.PostAsync("/auth/password", new { current = "wrong-one1", next = "brand-new1" })).Expect(HttpStatusCode.BadRequest);
        (await caller.PostAsync("/auth/password", new { current = Password, next = "brand-new1" })).Ok();

        (await caller.PostAsync("/auth/refresh", new { refreshToken = caller.RefreshToken })).Ok();
        (await other.PostAsync("/auth/refresh", new { refreshToken = other.RefreshToken })).Expect(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Two_step_verification_asks_for_a_code_and_a_recovery_code_works_once()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        var key = (await caller.PostAsync("/auth/2fa/setup")).Ok().Data.Text("key");
        (await caller.PostAsync("/auth/2fa/enable", new { code = "abc" })).Expect(HttpStatusCode.BadRequest);
        var recovery = (await caller.PostAsync("/auth/2fa/enable", new { code = Authenticator.Code(key) })).Ok().Data.GetProperty("recoveryCodes").EnumerateArray().Select(c => c.GetString()!).ToList();
        Assert.Equal(10, recovery.Distinct().Count());

        var challengeToken = await ChallengeAsync();
        (await Guest().PostAsync("/auth/2fa/login", new { challengeToken, code = Authenticator.Code(key) })).Ok();
        (await Guest().PostAsync("/auth/2fa/login", new { challengeToken, code = recovery[0].ToLowerInvariant() })).Ok();
        (await Guest().PostAsync("/auth/2fa/login", new { challengeToken, code = recovery[0] })).Expect(HttpStatusCode.BadRequest);
        (await Guest().PostAsync("/auth/2fa/login", new { challengeToken = "forged", code = recovery[1] })).Expect(HttpStatusCode.Unauthorized);

        (await caller.PostAsync("/auth/2fa/disable", new { password = Password, code = recovery[2] })).Ok();
        Assert.True((await Guest().PostAsync("/auth/login", new { email, password = Password })).Ok().Data.Has("session"));

        async Task<string> ChallengeAsync()
        {
            var login = (await Guest().PostAsync("/auth/login", new { email, password = Password })).Ok().Data;
            Assert.False(login.Has("session"));
            return login.Text("challengeToken");
        }
    }

    [Fact]
    public async Task A_password_reset_never_skips_the_second_step()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        var key = (await caller.PostAsync("/auth/2fa/setup")).Ok().Data.Text("key");
        (await caller.PostAsync("/auth/2fa/enable", new { code = Authenticator.Code(key) })).Ok();

        (await Guest().PostAsync("/auth/forgot", new { email })).Ok();
        var resetToken = (await Guest().PostAsync("/auth/reset/verify", new { email, code = CodeSentTo(email) })).Ok().Data.Text("resetToken");
        var reply = (await Guest().PostAsync("/auth/reset", new { email, resetToken, password = "brand-new1" })).Ok();

        Assert.False(reply.Body.Has("data"));
    }

    [Theory]
    [InlineData("/home")]
    [InlineData("/me")]
    [InlineData("/money/expenses")]
    public async Task Private_paths_need_a_session(string path)
    {
        var reply = (await Guest().GetAsync(path)).Expect(HttpStatusCode.Unauthorized);
        Assert.Equal("سجّل دخولك الأول.", reply.Message);
    }

    [Fact]
    public async Task Sentences_follow_the_language_asked_for()
    {
        var caller = Guest();
        caller.Language = "en-US,en;q=0.9";
        Assert.Equal("Sign in first.", (await caller.GetAsync("/me")).Message);
        Assert.Equal("We could not find it.", (await caller.GetAsync("/nowhere")).Expect(HttpStatusCode.NotFound).Message);
    }

    [Fact]
    public async Task A_refusal_says_whether_the_password_or_the_code_was_wrong()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);
        await RefusedAsync("wrongPassword", caller.PostAsync("/auth/password", new { current = "wrong-one1", next = "brand-new1" }));
        await RefusedAsync("wrongPassword", caller.DeleteAsync("/me", new { password = "wrong-one1" }));

        var key = (await caller.PostAsync("/auth/2fa/setup")).Ok().Data.Text("key");
        var code = Authenticator.Code(key);
        await RefusedAsync("wrongCode", caller.PostAsync("/auth/2fa/enable", new { code = Wrong(code) }));
        (await caller.PostAsync("/auth/2fa/enable", new { code })).Ok();
        await RefusedAsync("wrongPassword", caller.PostAsync("/auth/2fa/disable", new { password = "wrong-one1", code }));
        await RefusedAsync("wrongCode", caller.PostAsync("/auth/2fa/disable", new { password = Password, code = Wrong(code) }));

        var challengeToken = (await Guest().PostAsync("/auth/login", new { email, password = Password })).Ok().Data.Text("challengeToken");
        await RefusedAsync("wrongCode", Guest().PostAsync("/auth/2fa/login", new { challengeToken, code = Wrong(code) }));
    }

    [Fact]
    public async Task A_wrong_email_code_has_its_own_key_but_login_never_says_which_part_was_wrong()
    {
        var email = NewEmail();
        (await Guest().PostAsync("/auth/register", Registration(email))).Ok();
        await RefusedAsync("wrongCode", Guest().PostAsync("/auth/verify-email", new { email, code = Wrong(CodeSentTo(email)) }));
        await RefusedAsync("wrongCode", Guest().PostAsync("/auth/verify-email", new { email = NewEmail(), code = "123456" }));
        await RefusedAsync("wrongCode", Guest().PostAsync("/auth/reset/verify", new { email, code = "123456" }));

        foreach (var (who, password) in new[] { (email, "wrong-one1"), (NewEmail(), Password) })
        {
            var reply = (await Guest().PostAsync("/auth/login", new { email = who, password })).Expect(HttpStatusCode.BadRequest);
            Assert.False(reply.Body.TryGetProperty("code", out _));
        }
    }

    [Fact]
    public async Task Tokens_carry_no_email_and_the_database_keeps_only_a_hash()
    {
        var email = NewEmail();
        var caller = await SignUpAsync(email);

        var claims = Encoding.UTF8.GetString(Microsoft.IdentityModel.Tokens.Base64UrlEncoder.DecodeBytes(caller.AccessToken!.Split('.')[1]));
        Assert.DoesNotContain(email, claims);
        await using var context = TestDatabases.NewContext();
        var user = await context.Users.SingleAsync(x => x.Email == email);
        var stored = await context.RefreshTokens.Where(x => x.UserId == user.Id).Select(x => x.TokenHash).ToListAsync();
        Assert.DoesNotContain(caller.RefreshToken, stored);
        Assert.Contains(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(caller.RefreshToken!))), stored);
    }

    private static string Wrong(string code) => code == "000000" ? "000001" : "000000";

    private static async Task RefusedAsync(string code, Task<ApiReply> reply) => Assert.Equal(code, (await reply).Expect(HttpStatusCode.BadRequest).Body.TryGetProperty("code", out var found) ? found.GetString() : null);
}
