namespace Meezan.WebApi.Contracts.V1;

public sealed record ResetPasswordBody(string Email, string ResetToken, string Password);
