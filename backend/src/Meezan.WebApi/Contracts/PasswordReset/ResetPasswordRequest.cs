namespace Meezan.WebApi.Contracts.PasswordReset;

public sealed record ResetPasswordRequest(string ResetToken, string NewPassword);
