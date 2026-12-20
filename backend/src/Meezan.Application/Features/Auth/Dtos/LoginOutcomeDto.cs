namespace Meezan.Application.Features.Auth.Dtos;

public sealed record LoginOutcomeDto(
    AuthSessionResultDto? Session,
    TwoFactorLoginChallengeDto? Challenge);
