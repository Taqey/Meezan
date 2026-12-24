namespace Meezan.Migrate.Old;

public sealed record OldUser(
    string Id, string? UserName, string? NormalizedUserName, string? Email, string? NormalizedEmail, bool EmailConfirmed, string? PasswordHash, string? SecurityStamp, string? ConcurrencyStamp,
    string? PhoneNumber, bool PhoneNumberConfirmed, bool TwoFactorEnabled, DateTimeOffset? LockoutEnd, bool LockoutEnabled, int AccessFailedCount, DateTime CreatedAtUtc);
