using System.Security.Cryptography;
using System.Text;
using Meezan.Application.Common.Interfaces.Caching;

namespace Meezan.Infrastructure.Identity;

public interface IOtpService
{
    string GenerateAndStore(string purpose, string channel, string identifier, string userId, TimeSpan? ttl = null);
    (bool Success, string? UserId, string? ErrorMessage) Verify(string purpose, string channel, string identifier, string code);
    string IssueOneTimeToken(string purpose, string payload, TimeSpan? ttl = null);
    string? PeekOneTimeToken(string purpose, string token);
    string? ConsumeOneTimeToken(string purpose, string token);
}

public sealed class OtpService : IOtpService
{
    private const int MaxAttempts = 5;
    private static readonly TimeSpan DefaultOtpTtl = TimeSpan.FromMinutes(10);
    private readonly IMarketCacheService _cache;

    private sealed class OtpEntry
    {
        public required byte[] CodeHash { get; init; }
        public required string UserId { get; init; }
        public int Attempts { get; set; }
    }

    public OtpService(IMarketCacheService cache)
    {
        _cache = cache;
    }

    public string GenerateAndStore(string purpose, string channel, string identifier, string userId, TimeSpan? ttl = null)
    {
        var numeric = RandomNumberGenerator.GetInt32(0, 1_000_000);
        var code = numeric.ToString("D6");
        var key = BuildKey(purpose, channel, identifier);

        var entry = new OtpEntry
        {
            CodeHash = SHA256.HashData(Encoding.UTF8.GetBytes(code)),
            UserId = userId,
            Attempts = 0
        };

        _cache.SetAsync(key, entry, ttl ?? DefaultOtpTtl).GetAwaiter().GetResult();
        return code;
    }

    public (bool Success, string? UserId, string? ErrorMessage) Verify(string purpose, string channel, string identifier, string code)
    {
        var key = BuildKey(purpose, channel, identifier);
        var entry = _cache.GetAsync<OtpEntry>(key).GetAwaiter().GetResult();
        if (entry is null)
            return (false, null, "انتهت صلاحية رمز التحقق أو لم يتم طلبه.");

        if (entry.Attempts >= MaxAttempts)
        {
            _cache.RemoveAsync(key).GetAwaiter().GetResult();
            return (false, null, "تم تجاوز الحد الأقصى لمحاولات التحقق. اطلب رمزاً جديداً.");
        }

        entry.Attempts++;
        var candidateHash = SHA256.HashData(Encoding.UTF8.GetBytes(code.Trim()));
        if (!CryptographicOperations.FixedTimeEquals(entry.CodeHash, candidateHash))
            return (false, null, "رمز التحقق غير صحيح.");

        _cache.RemoveAsync(key).GetAwaiter().GetResult();
        return (true, entry.UserId, null);
    }

    public string IssueOneTimeToken(string purpose, string payload, TimeSpan? ttl = null)
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        var key = $"ott:{purpose}:{HashToken(token)}";
        _cache.SetAsync(key, payload, ttl ?? TimeSpan.FromMinutes(10)).GetAwaiter().GetResult();
        return token;
    }

    public string? PeekOneTimeToken(string purpose, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var key = $"ott:{purpose}:{HashToken(token)}";
        return _cache.GetAsync<string>(key).GetAwaiter().GetResult();
    }

    public string? ConsumeOneTimeToken(string purpose, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var key = $"ott:{purpose}:{HashToken(token)}";
        var payload = _cache.GetAsync<string>(key).GetAwaiter().GetResult();
        if (payload is not null)
        {
            _cache.RemoveAsync(key).GetAwaiter().GetResult();
            return payload;
        }
        return null;
    }

    private static string BuildKey(string purpose, string channel, string identifier)
    {
        var normalized = identifier.Trim().ToLowerInvariant();
        return $"otp:{purpose}:{channel.ToLowerInvariant()}:{normalized}";
    }

    private static string HashToken(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
