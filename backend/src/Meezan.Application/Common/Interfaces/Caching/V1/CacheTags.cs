using System.Security.Cryptography;
using System.Text;

namespace Meezan.Application.Common.Interfaces.Caching.V1;

/// <summary>Changing one stock evicts its own tag and the list, nothing else.</summary>
public static class CacheTags
{
    public const string Stocks = "stocks";
    public const string Funds = "funds";
    public const string Indices = "indices";
    public const string Sectors = "sectors";
    public const string Shariah = "shariah";
    public const string Assumptions = "assumptions";
    public const string Legal = "legal";
    public const string Lessons = "lessons";
    public const string Categories = "categories";
    public const string UserPrefix = "user:";

    public static string Stock(string ticker) => "stock:" + ticker.ToUpperInvariant();

    public static string Fund(string code) => "fund:" + code.ToUpperInvariant();

    /// <summary>A short hash, not the id itself: the cache library may print its keys and tags.</summary>
    public static string User(string userId) => UserPrefix + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(userId)).AsSpan(0, 12));
}
