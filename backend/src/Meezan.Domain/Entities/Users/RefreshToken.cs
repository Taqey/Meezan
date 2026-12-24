namespace Meezan.Domain.Entities.Users;

/// <summary>Only the SHA-256 hash of the token is stored. Tokens of one sign-in share a family, so reuse of an old one can revoke all of them.</summary>
public sealed class RefreshToken
{
    private RefreshToken() { }

    public long Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string TokenHash { get; private set; } = string.Empty;
    public Guid FamilyId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public static RefreshToken Create(string userId, string tokenHash, Guid familyId, DateTime now, DateTime expiresAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(expiresAt, now);
        return new RefreshToken { UserId = userId, TokenHash = tokenHash, FamilyId = familyId, CreatedAt = now, ExpiresAt = expiresAt };
    }

    public bool IsActive(DateTime now) => RevokedAt is null && ExpiresAt > now;

    public void Revoke(DateTime now) => RevokedAt ??= now;
}
