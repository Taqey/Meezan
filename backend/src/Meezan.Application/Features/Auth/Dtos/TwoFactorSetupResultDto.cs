namespace Meezan.Application.Features.Auth.Dtos;

public sealed record TwoFactorSetupResultDto(
    string SharedKey,
    string AuthenticatorUri,
    bool TwoFactorEnabled);
