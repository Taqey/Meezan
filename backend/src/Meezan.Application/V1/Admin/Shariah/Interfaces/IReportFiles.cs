namespace Meezan.Application.V1.Admin.Shariah.Interfaces;

/// <summary>The PDF lists the sources publish, one per source.</summary>
public interface IReportFiles
{
    /// <summary>False when it is not a PDF; the old file stays then.</summary>
    Task<bool> SaveAsync(string source, Stream file, CancellationToken cancellationToken = default);
}
