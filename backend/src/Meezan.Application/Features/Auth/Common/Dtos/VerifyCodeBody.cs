namespace Meezan.Application.Features.Auth.Common.Dtos;

public sealed record VerifyCodeBody(
    string Email,
    string Code);
