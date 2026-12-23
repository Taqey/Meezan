using System.Security.Cryptography;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Auth.Interfaces;

namespace Meezan.Application.V1.Auth.Helpers;

/// <summary>Ten one-time codes shown once. The alphabet leaves out letters that look alike.</summary>
public static class RecoveryCodes
{
    private const int Count = 10;
    private const int Length = 10;
    private const string Alphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

    public static IReadOnlyList<string> Generate() =>
        [.. Enumerable.Range(0, Count).Select(_ => RandomNumberGenerator.GetString(Alphabet, Length).Insert(Length / 2, "-"))];

    public static string Hash(ISessionTokens tokens, string code) => tokens.Hash(code.Replace("-", "").Replace(" ", "").ToUpperInvariant());

    /// <summary>Marks the code used when it is one of the user's; the caller saves.</summary>
    public static async Task<bool> TryUseAsync(IUnitOfWork work, ISessionTokens tokens, string userId, string code, DateTime now, CancellationToken cancellationToken)
    {
        var hash = Hash(tokens, code);
        var match = (await work.Accounts.GetUnusedRecoveryCodesAsync(userId, cancellationToken)).FirstOrDefault(c => c.CodeHash == hash);
        return match?.TryUse(now) == true;
    }
}
