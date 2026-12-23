namespace Meezan.Application.V1.Contracts.Account;

public sealed record VerifyCodeBody(
    string Email,
    string Code);
