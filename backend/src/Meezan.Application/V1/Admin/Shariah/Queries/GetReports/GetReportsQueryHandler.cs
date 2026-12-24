using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Shariah.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Queries.GetReports;

public sealed class GetReportsQueryHandler(IReportFileReadService files) : IRequestHandler<GetReportsQuery, ApiResponse<IReadOnlyList<ReportFileDto>>>
{
    public Task<ApiResponse<IReadOnlyList<ReportFileDto>>> Handle(GetReportsQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(ApiResponse<IReadOnlyList<ReportFileDto>>.Success(files.List(), Messages.Done));
}
