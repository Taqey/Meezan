namespace Meezan.Application.Features.Auth.Dtos;

public sealed record TwoFactorLoginChallengeDto(
    bool RequiresTwoFactor,
    string ChallengeToken,
    bool HasPhone,
    bool HasEmail);
