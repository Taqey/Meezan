using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Queries.OpenReport;

public sealed record OpenReportQuery(string Source) : IRequest<ApiResponse<Stream>>;
