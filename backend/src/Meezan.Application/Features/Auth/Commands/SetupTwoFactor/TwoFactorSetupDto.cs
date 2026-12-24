namespace Meezan.Application.Features.Auth.Commands.SetupTwoFactor;

public sealed record TwoFactorSetupDto(
    string Key,
    string Uri);
