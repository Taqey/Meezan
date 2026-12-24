namespace Meezan.FunctionalTests.Support;

[Collection(ApiCollection.Name)]
public abstract class ApiTest
{
    protected const string Password = "password1";

    protected ApiTest(ApiHost host)
    {
        Host = host;
        host.Time.Reset();
    }

    protected ApiHost Host { get; }
    protected static DateOnly Today => ManualTime.StartDay;

    protected ApiCaller Guest() => new(Host.CreateClient());

    protected static string NewEmail() => $"{Guid.NewGuid():N}@example.test";

    protected static string NewId() => Guid.NewGuid().ToString("N");

    protected static object Registration(string email, params string[] incomeKinds) => new
    {
        email,
        password = Password,
        firstName = "Mona",
        lastName = "Ahmed",
        birthYear = 1995,
        gender = "female",
        incomeKinds = incomeKinds.Length == 0 ? ["salary"] : incomeKinds,
        dependants = 0,
        hasSecondIncome = (bool?)null,
        lang = "ar",
        acceptedTermsVersion = 1,
        acceptedPrivacyVersion = 1,
    };

    /// <summary>A confirmed account with an open session.</summary>
    protected async Task<ApiCaller> SignUpAsync(string? email = null, params string[] incomeKinds)
    {
        email ??= NewEmail();
        var caller = Guest();
        (await caller.PostAsync("/auth/register", Registration(email, incomeKinds))).Ok();
        caller.Use((await caller.PostAsync("/auth/verify-email", new { email, code = CodeSentTo(email) })).Ok().Data);
        return caller;
    }

    /// <summary>Usual income 9,000 on the 1st, essentials 3,000, nothing else, and this month's salary recorded.</summary>
    protected async Task<ApiCaller> SalariedAsync(decimal salary = 9000)
    {
        var caller = await SignUpAsync();
        (await caller.PutAsync("/money/setup", new { usualIncome = 9000, payday = new { fromDay = 1, toDay = 5 }, essentials = 3000, noCommitments = true, savingsDone = true })).Ok();
        (await caller.PostAsync("/money/payments", new { clientId = NewId(), kind = "salary", amount = salary, on = "2026-12-01" })).Ok();
        return caller;
    }

    protected static object Expense(int categoryId, decimal amount, string on = "2026-12-24", string? clientId = null, string? note = null) =>
        new { clientId = clientId ?? NewId(), amount, categoryId, on, note };

    /// <summary>The digits in the last email written for this address.</summary>
    protected string CodeSentTo(string email)
    {
        var text = LastEmailTo(email) ?? throw new InvalidOperationException("No email was written.");
        return System.Text.RegularExpressions.Regex.Match(text.Split("\n\n", 2)[1], @"\d{6}").Value;
    }

    protected string? LastEmailTo(string email) => Directory.Exists(Host.MailFolder)
        ? Directory.GetFiles(Host.MailFolder).Order().Reverse().Select(File.ReadAllText).FirstOrDefault(text => text.StartsWith($"To: {email}\n", StringComparison.OrdinalIgnoreCase))
        : null;
}
