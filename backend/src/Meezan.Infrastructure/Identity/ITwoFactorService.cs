using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace Meezan.Infrastructure.Identity;

public interface ITwoFactorService
{
    Task<TwoFactorSetupDto> GetOrCreateSetupAsync(ApplicationUser user);
    Task<(bool Success, string? ErrorMessage)> EnableAsync(ApplicationUser user, string code);
    Task<(bool Success, string? ErrorMessage)> DisableAsync(ApplicationUser user, string? password, string? code);
    string CreateLoginChallenge(ApplicationUser user);
    Task<(bool Valid, ApplicationUser? User, string? ErrorMessage)> VerifyLoginChallengeAsync(string challengeToken, string code, string? method);
    Task<(bool Sent, OtpDeliveryResult? Delivery, string? ErrorMessage)> SendLoginOtpAsync(string challengeToken, string channel, CancellationToken ct);
}
