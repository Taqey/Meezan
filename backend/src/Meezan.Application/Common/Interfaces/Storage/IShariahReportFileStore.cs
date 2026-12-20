namespace Meezan.Application.Common.Interfaces.Storage;

public interface IShariahReportFileStore
{
    string? ResolveOpinionsJsonPath(string? requestedPath, string defaultFileName);
    Task<string> ReadTextFileAsync(string path, CancellationToken cancellationToken = default);
    Task<string?> StorePdfAsync(string sourcePath, string fileName, string storageSubPath, CancellationToken cancellationToken = default);
}
