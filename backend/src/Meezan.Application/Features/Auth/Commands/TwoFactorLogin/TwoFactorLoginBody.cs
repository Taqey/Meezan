namespace Meezan.Application.Features.Auth.Commands.TwoFactorLogin;

public sealed record TwoFactorLoginBody(
    string ChallengeToken,
    string Code);
