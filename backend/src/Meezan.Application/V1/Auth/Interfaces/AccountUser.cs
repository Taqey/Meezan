namespace Meezan.Application.V1.Auth.Interfaces;

public sealed record AccountUser(string Id, string Email, bool EmailConfirmed, bool TwoFactorEnabled);
