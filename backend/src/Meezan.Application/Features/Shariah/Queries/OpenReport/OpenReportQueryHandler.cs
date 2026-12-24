using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Shariah.Queries.OpenReport;

public sealed class OpenReportQueryHandler(IReportFileReadService files) : IRequestHandler<OpenReportQuery, ApiResponse<Stream>>
{
    public Task<ApiResponse<Stream>> Handle(OpenReportQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(files.Open(request.Source) is { } file
            ? ApiResponse<Stream>.Success(file, Messages.Done)
            : ApiResponse<Stream>.NotFound(Messages.NotFound));
}
