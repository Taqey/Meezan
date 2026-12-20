namespace Meezan.WebApi.Contracts.Auth;

public sealed record UpdateProfileRequest(
    string? FullName,
    string? Email,
    string? PhoneNumber);
