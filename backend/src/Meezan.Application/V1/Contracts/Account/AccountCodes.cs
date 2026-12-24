namespace Meezan.Application.V1.Contracts.Account;

/// <summary>Values of <c>code</c> in a refusal that the app acts on.</summary>
public static class AccountCodes
{
    public const string DetailsRequired = "detailsRequired";
    public const string TermsRequired = "termsRequired";

    /// <summary>Never on login, which does not say which part was wrong.</summary>
    public const string WrongPassword = "wrongPassword";

    /// <summary>A code from an email, the authenticator app or the recovery list.</summary>
    public const string WrongCode = "wrongCode";
}
