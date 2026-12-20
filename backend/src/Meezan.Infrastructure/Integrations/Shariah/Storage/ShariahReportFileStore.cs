using System.Text;
using Meezan.Application.Common.Interfaces.Storage;

namespace Meezan.Infrastructure.Integrations.Shariah.Storage;

public sealed class ShariahReportFileStore : IShariahReportFileStore
{
    public string? ResolveOpinionsJsonPath(string? requestedPath, string defaultFileName)
    {
        if (!string.IsNullOrWhiteSpace(requestedPath))
        {
            return File.Exists(requestedPath) ? Path.GetFullPath(requestedPath) : null;
        }

        var starts = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory };
        foreach (var start in starts)
        {
            var dir = new DirectoryInfo(start);
            for (var i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
            {
                var candidate = Path.Combine(dir.FullName, defaultFileName);
                if (File.Exists(candidate))
                    return candidate;
            }
        }

        return null;
    }

    public Task<string> ReadTextFileAsync(string path, CancellationToken cancellationToken = default)
        => File.ReadAllTextAsync(path, Encoding.UTF8, cancellationToken);

    public Task<string?> StorePdfAsync(
        string sourcePath,
        string fileName,
        string storageSubPath,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(sourcePath))
            return Task.FromResult<string?>(null);

        var webRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        var storageDir = Path.Combine(webRoot, storageSubPath);
        Directory.CreateDirectory(storageDir);

        var destPath = Path.Combine(storageDir, fileName);
        File.Copy(sourcePath, destPath, true);

        return Task.FromResult<string?>($"/{storageSubPath}/{fileName}");
    }
}
