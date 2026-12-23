using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.ReadServices;

public interface IReportFileReadService
{
    IReadOnlyList<ReportFileDto> List();

    /// <summary>Null when the source is unknown or has no file.</summary>
    Stream? Open(string source);
}
