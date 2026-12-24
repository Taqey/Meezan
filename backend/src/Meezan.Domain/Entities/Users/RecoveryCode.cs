namespace Meezan.Domain.Entities.Users;

/// <summary>One-time code that replaces the authenticator. Only its hash is stored.</summary>
public sealed class RecoveryCode
{
    private RecoveryCode() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string CodeHash { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UsedAt { get; private set; }

    public static RecoveryCode Create(string userId, string codeHash, DateTime now)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(codeHash);
        return new RecoveryCode { UserId = userId, CodeHash = codeHash, CreatedAt = now };
    }

    /// <summary>False when the code was already used.</summary>
    public bool TryUse(DateTime now)
    {
        if (UsedAt is not null) return false;
        UsedAt = now;
        return true;
    }
}
