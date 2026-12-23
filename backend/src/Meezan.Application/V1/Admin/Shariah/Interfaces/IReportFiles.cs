using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Interfaces;

/// <summary>The PDF lists the sources publish, one per source.</summary>
public interface IReportFiles
{
    IReadOnlyList<ReportFileDto> List();
    Stream? Open(string source);

    /// <summary>False when it is not a PDF; the old file stays then.</summary>
    Task<bool> SaveAsync(string source, Stream file, CancellationToken cancellationToken = default);
}
