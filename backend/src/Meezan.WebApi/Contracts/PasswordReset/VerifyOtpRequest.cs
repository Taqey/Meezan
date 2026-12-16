namespace Meezan.WebApi.Contracts.PasswordReset;

public sealed record VerifyOtpRequest(string Channel, string Identifier, string Code);
