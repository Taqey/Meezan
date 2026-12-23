using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Shariah.Queries.OpenReport;

public sealed record OpenReportQuery(string Source) : IRequest<ApiResponse<Stream>>;
