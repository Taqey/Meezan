namespace Meezan.Infrastructure.Identity;

public interface IJwtTokenService
{
    (string AccessToken, DateTime ExpiresAtUtc) CreateAccessToken(ApplicationUser user, IEnumerable<string> roles);
    (string PlainToken, string TokenHash, DateTime ExpiresAtUtc) CreateRefreshToken();
    string HashToken(string plainToken);
}
