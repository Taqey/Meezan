namespace Meezan.Application.Features.Auth.Dtos;

public sealed record OAuthStartOutcomeDto(
    bool Ok,
    string? AuthorizationUrl,
    string? ErrorMessage,
    int StatusCode);
