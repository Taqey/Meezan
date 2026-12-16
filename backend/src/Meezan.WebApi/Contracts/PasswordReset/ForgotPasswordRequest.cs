namespace Meezan.WebApi.Contracts.PasswordReset;

public sealed record ForgotPasswordRequest(string Channel, string Identifier);
