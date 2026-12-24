namespace Meezan.Migrate.Old;

public sealed record OldHolding(string UserId, string Bucket, decimal CurrentValueEgp, DateTime UpdatedAtUtc);
