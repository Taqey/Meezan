namespace Meezan.WebApi.HostingV1;

/// <summary>What every environment but Local must set. The host names all that is missing at once and never fills one in by itself.</summary>
public static class RequiredSettings
{
    public const string Origins = "Cors:Origins";
    public const string FilesFolder = "Files:Folder";
    private const string SigningKey = "Session:SigningKey";
    private const string Redis = "MeezanStorage:Redis";

    /// <summary>Written in place of a Redis address on a server that has none, so memory alone is a choice and not an oversight.</summary>
    private const string NoRedis = "none";
    private const int ShortestKey = 32;

    /// <summary>In the order of docs/deploy.md.</summary>
    public static IReadOnlyList<string> Names { get; } =
    [
        "MeezanStorage:Sql", "MeezanStorage:Mongo", "MeezanStorage:MongoDatabase", Redis, "MeezanStorage:AllowRemoteHosts", SigningKey,
        "Smtp:Host", "Smtp:Port", "Smtp:From", "Smtp:Username", "Smtp:Password", Origins, FilesFolder,
    ];

    /// <summary>Messages carry names only, never a value.</summary>
    public static void Check(ConfigurationManager configuration)
    {
        var missing = Names.Where(name => !IsSet(configuration.GetSection(name))).ToList();
        if (missing.Count > 0) throw new InvalidOperationException($"The API does not start: these settings are missing: {string.Join(", ", missing)}. See docs/deploy.md.");
        if (!IsKey(configuration[SigningKey]!)) throw new InvalidOperationException($"The API does not start: {SigningKey} must be base64 of at least {ShortestKey} bytes.");
        if (configuration[Redis] == NoRedis) configuration[Redis] = string.Empty;
    }

    public static string[] ReadOrigins(IConfiguration configuration) => configuration.GetSection(Origins).Get<string[]>() ?? [];

    private static bool IsSet(IConfigurationSection section) => !string.IsNullOrWhiteSpace(section.Value) || section.GetChildren().Any(child => !string.IsNullOrWhiteSpace(child.Value));

    private static bool IsKey(string text)
    {
        var bytes = new byte[text.Length];
        return Convert.TryFromBase64String(text, bytes, out var length) && length >= ShortestKey;
    }
}
