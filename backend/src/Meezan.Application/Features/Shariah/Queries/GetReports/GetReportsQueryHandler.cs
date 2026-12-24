using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Shariah.Queries.GetReports;

public sealed class GetReportsQueryHandler(IReportFileReadService files) : IRequestHandler<GetReportsQuery, ApiResponse<IReadOnlyList<ReportFileDto>>>
{
    public Task<ApiResponse<IReadOnlyList<ReportFileDto>>> Handle(GetReportsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(ApiResponse<IReadOnlyList<ReportFileDto>>.Success(files.List(), Messages.Done));
}
