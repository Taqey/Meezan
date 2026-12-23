namespace Meezan.Application.V1.Contracts.Account;

/// <summary>Either a session or a second step is present, never both.</summary>
public sealed record LoginResultDto(
    SessionDto? Session = null,
    string? ChallengeToken = null,
    bool? EmailUnverified = null);
