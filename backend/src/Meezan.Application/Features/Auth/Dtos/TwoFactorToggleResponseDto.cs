namespace Meezan.Application.Features.Auth.Dtos;

public sealed record TwoFactorToggleResponseDto(bool TwoFactorEnabled, string Message);
