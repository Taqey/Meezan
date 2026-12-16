namespace Meezan.WebApi.Contracts.TwoFactor;

public sealed record SendLoginOtpRequest(string ChallengeToken, string Channel = "email");
