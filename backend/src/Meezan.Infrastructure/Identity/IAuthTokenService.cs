using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Identity;

public interface IAuthTokenService
{
    Task<AuthSessionDto> IssueSessionAsync(ApplicationUser user, CancellationToken ct);
    Task<(AuthSessionDto? Session, string? ErrorMessage, bool Unauthorized)> RefreshAsync(string refreshToken, CancellationToken ct);
    Task RevokeRefreshTokenAsync(string? refreshToken, CancellationToken ct);
    Task RevokeAllUserTokensAsync(string userId, CancellationToken ct);
    Task<AuthUserDto> BuildUserDtoAsync(ApplicationUser user);
}
