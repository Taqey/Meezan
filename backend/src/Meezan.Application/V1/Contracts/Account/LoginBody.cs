namespace Meezan.Application.V1.Contracts.Account;

public sealed record LoginBody(
    string Email,
    string Password);
