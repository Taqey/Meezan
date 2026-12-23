namespace Meezan.Application.V1.Contracts.Account;

/// <summary>Shown once; only their hashes are stored.</summary>
public sealed record RecoveryCodesDto(IReadOnlyList<string> RecoveryCodes);
