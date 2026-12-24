namespace Meezan.WebApi.Requests;

public sealed record ResetPasswordBody(string Email, string ResetToken, string Password);
