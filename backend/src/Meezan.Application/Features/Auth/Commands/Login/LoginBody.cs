namespace Meezan.Application.Features.Auth.Commands.Login;

public sealed record LoginBody(
    string Email,
    string Password);
