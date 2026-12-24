using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Dashboard.Common.Dtos;

namespace Meezan.Application.Features.Dashboard.Queries.GetMonth;

public sealed record GetMonthQuery : IRequest<ApiResponse<MonthSummaryDto>>;
