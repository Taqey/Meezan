namespace Meezan.WebApi.Contracts.TwoFactor;

public sealed record VerifyLoginTwoFactorRequest(string ChallengeToken, string Code, string? Method = "totp");
