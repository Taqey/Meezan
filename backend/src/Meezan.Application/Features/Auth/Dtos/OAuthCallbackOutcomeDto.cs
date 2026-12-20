namespace Meezan.Application.Features.Auth.Dtos;

public sealed record OAuthCallbackOutcomeDto(
    bool Ok,
    string? RedirectUrl,
    string? ErrorMessage);
