using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Queries.GetReports;

public sealed record GetReportsQuery : IRequest<ApiResponse<IReadOnlyList<ReportFileDto>>>;
