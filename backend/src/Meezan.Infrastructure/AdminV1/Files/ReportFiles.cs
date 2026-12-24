using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Shariah.Queries.GetReports;
using Meezan.Domain.Market;

namespace Meezan.Infrastructure.AdminV1.Files;

internal sealed class ReportFiles(string folder) : IReportFiles, IReportFileReadService
{
    public IReadOnlyList<ReportFileDto> List() => [.. ShariahSources.WithReports.Select(source =>
    {
        var file = new FileInfo(PathOf(source));
        return file.Exists ? new ReportFileDto(source, true, file.LastWriteTimeUtc, file.Length) : new ReportFileDto(source, false, null, null);
    })];

    public Stream? Open(string source) => ShariahSources.WithReports.Contains(source) && File.Exists(PathOf(source)) ? File.OpenRead(PathOf(source)) : null;

    public async Task<bool> SaveAsync(string source, Stream file, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(folder);
        var temporary = Path.Combine(folder, Path.GetRandomFileName());
        try
        {
            await using (var target = File.Create(temporary)) await file.CopyToAsync(target, cancellationToken);
            if (!await IsPdfAsync(temporary, cancellationToken)) return false;
            File.Move(temporary, PathOf(source), overwrite: true);
            return true;
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private static async Task<bool> IsPdfAsync(string path, CancellationToken cancellationToken)
    {
        await using var file = File.OpenRead(path);
        var start = new byte[5];
        return await file.ReadAtLeastAsync(start, start.Length, throwOnEndOfStream: false, cancellationToken) == start.Length && start.AsSpan().SequenceEqual("%PDF-"u8);
    }

    /// <summary>The name comes from our own list of sources, never from the request.</summary>
    private string PathOf(string source) => Path.Combine(folder, ShariahSources.WithReports.Single(x => x == source) + ".pdf");
}
