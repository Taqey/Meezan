using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Commands.RecomputeSectorDailyRange;

public sealed record RecomputeSectorDailyRangeCommand(DateOnly FromDate, DateOnly ToDate)
    : IRequest<ApiResponse<RecomputeSectorDailyRangeResultDto>>;
