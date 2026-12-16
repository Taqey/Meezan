namespace Meezan.WebApi.Contracts.Auth;

public sealed record RegisterRequest(string Email, string Password, string FullName, string? PhoneNumber = null);
