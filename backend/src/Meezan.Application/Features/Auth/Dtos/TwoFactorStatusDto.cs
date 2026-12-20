namespace Meezan.Application.Features.Auth.Dtos;

public sealed record TwoFactorStatusDto(bool TwoFactorEnabled, bool HasPhone);
