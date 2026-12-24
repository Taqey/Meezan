using Meezan.Application.Features.Shariah.Queries.GetReports;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IReportFileReadService
{
    IReadOnlyList<ReportFileDto> List();

    /// <summary>Null when the source is unknown or has no file.</summary>
    Stream? Open(string source);
}
