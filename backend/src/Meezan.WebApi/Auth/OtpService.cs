using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace Meezan.WebApi.Auth;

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
    private readonly IMemoryCache _cache;

    private sealed class OtpEntry
    {
        public required byte[] CodeHash { get; init; }
        public required string UserId { get; init; }
        public int Attempts { get; set; }
    }

    public OtpService(IMemoryCache cache)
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

        _cache.Set(key, entry, ttl ?? DefaultOtpTtl);
        return code;
    }

    public (bool Success, string? UserId, string? ErrorMessage) Verify(string purpose, string channel, string identifier, string code)
    {
        var key = BuildKey(purpose, channel, identifier);
        if (!_cache.TryGetValue<OtpEntry>(key, out var entry) || entry is null)
            return (false, null, "انتهت صلاحية رمز التحقق أو لم يتم طلبه.");

        if (entry.Attempts >= MaxAttempts)
        {
            _cache.Remove(key);
            return (false, null, "تم تجاوز الحد الأقصى لمحاولات التحقق. اطلب رمزاً جديداً.");
        }

        entry.Attempts++;
        var candidateHash = SHA256.HashData(Encoding.UTF8.GetBytes(code.Trim()));
        if (!CryptographicOperations.FixedTimeEquals(entry.CodeHash, candidateHash))
            return (false, null, "رمز التحقق غير صحيح.");

        _cache.Remove(key);
        return (true, entry.UserId, null);
    }

    public string IssueOneTimeToken(string purpose, string payload, TimeSpan? ttl = null)
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        var token = Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        var key = $"ott:{purpose}:{HashToken(token)}";
        _cache.Set(key, payload, ttl ?? TimeSpan.FromMinutes(10));
        return token;
    }

    public string? PeekOneTimeToken(string purpose, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var key = $"ott:{purpose}:{HashToken(token)}";
        return _cache.TryGetValue<string>(key, out var payload) ? payload : null;
    }

    public string? ConsumeOneTimeToken(string purpose, string token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        var key = $"ott:{purpose}:{HashToken(token)}";
        if (_cache.TryGetValue<string>(key, out var payload))
        {
            _cache.Remove(key);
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
