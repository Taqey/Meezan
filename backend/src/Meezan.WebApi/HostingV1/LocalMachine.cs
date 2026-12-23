using System.Security.Cryptography;

namespace Meezan.WebApi.HostingV1;

/// <summary>Files that stay on the developer's machine: emails and the signing key. The folder is ignored by git.</summary>
public sealed class LocalMachine(string folder)
{
    public const string EnvironmentName = "Local";

    public string MailFolder => Path.Combine(folder, "mail");
    public string FilesFolder => Path.Combine(folder, "files");

    /// <summary>backend/.local, or Local:Folder when it is set.</summary>
    public static LocalMachine From(WebApplicationBuilder builder) =>
        new(builder.Configuration["Local:Folder"] ?? Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", ".local")));

    /// <summary>Made once on each machine, so no key is ever in the repository.</summary>
    public string SigningKey()
    {
        var file = Path.Combine(folder, "session.key");
        if (File.Exists(file)) return File.ReadAllText(file);
        Directory.CreateDirectory(folder);
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        File.WriteAllText(file, key);
        return key;
    }
}
