using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Infrastructure.Identity;

internal static class IdentityDtoMapper
{
    public static AuthUserProfileDto ToProfileDto(AuthUserDto dto) => new(
        dto.Id,
        dto.Email,
        dto.FullName,
        dto.Roles,
        dto.TwoFactorEnabled,
        dto.PhoneNumber,
        dto.EmailConfirmed);

    public static AuthSessionResultDto ToSessionResultDto(AuthSessionDto dto) => new(
        dto.AccessToken,
        dto.ExpiresAtUtc,
        dto.RefreshToken,
        dto.RefreshExpiresAtUtc,
        ToProfileDto(dto.User));
}
