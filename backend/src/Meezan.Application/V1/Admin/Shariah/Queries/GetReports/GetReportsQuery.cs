using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Queries.GetReports;

public sealed record GetReportsQuery : IRequest<ApiResponse<IReadOnlyList<ReportFileDto>>>;
