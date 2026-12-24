namespace Meezan.Application.Features.Auth.Common.Models;

public sealed record AccountUser(string Id, string Email, bool EmailConfirmed, bool TwoFactorEnabled);
