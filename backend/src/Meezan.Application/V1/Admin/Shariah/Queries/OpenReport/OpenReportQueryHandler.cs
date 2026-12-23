using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Shariah.Interfaces;
using Meezan.Application.V1.Common.Text;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Shariah.Queries.OpenReport;

public sealed class OpenReportQueryHandler(IReportFiles files) : IRequestHandler<OpenReportQuery, ApiResponse<Stream>>
{
    public Task<ApiResponse<Stream>> Handle(OpenReportQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(ShariahSources.WithReports.Contains(request.Source) && files.Open(request.Source) is { } file
            ? ApiResponse<Stream>.Success(file, Messages.Done)
            : ApiResponse<Stream>.NotFound(Messages.NotFound));
}
