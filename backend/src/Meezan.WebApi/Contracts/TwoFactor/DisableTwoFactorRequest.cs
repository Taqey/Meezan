namespace Meezan.WebApi.Contracts.TwoFactor;

public sealed record DisableTwoFactorRequest(string? Password, string? Code);
