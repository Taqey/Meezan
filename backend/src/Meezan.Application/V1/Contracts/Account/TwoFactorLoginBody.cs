namespace Meezan.Application.V1.Contracts.Account;

public sealed record TwoFactorLoginBody(
    string ChallengeToken,
    string Code);
