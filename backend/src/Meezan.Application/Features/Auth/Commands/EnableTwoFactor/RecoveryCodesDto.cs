namespace Meezan.Application.Features.Auth.Commands.EnableTwoFactor;

/// <summary>Shown once; only their hashes are stored.</summary>
public sealed record RecoveryCodesDto(IReadOnlyList<string> RecoveryCodes);
