using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Commands.RecomputeSectorDailyRange;

public sealed class RecomputeSectorDailyRangeCommandHandler
    : IRequestHandler<RecomputeSectorDailyRangeCommand, ApiResponse<RecomputeSectorDailyRangeResultDto>>
{
    private readonly ISectorDailyService _sectorDailyService;

    public RecomputeSectorDailyRangeCommandHandler(ISectorDailyService sectorDailyService)
    {
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<RecomputeSectorDailyRangeResultDto>> Handle(
        RecomputeSectorDailyRangeCommand request,
        CancellationToken cancellationToken)
    {
        if (request.FromDate > request.ToDate)
        {
            return ApiResponse<RecomputeSectorDailyRangeResultDto>.Failure("fromDate cannot be greater than toDate.");
        }

        var days = request.ToDate.DayNumber - request.FromDate.DayNumber + 1;
        if (days > 31)
        {
            return ApiResponse<RecomputeSectorDailyRangeResultDto>.Failure("Range cannot exceed 31 days.");
        }

        var recomputedCount = await _sectorDailyService.RecomputeDateRangeAsync(
            request.FromDate,
            request.ToDate,
            cancellationToken);

        return ApiResponse<RecomputeSectorDailyRangeResultDto>.Success(new RecomputeSectorDailyRangeResultDto(
            true,
            days,
            recomputedCount));
    }
}
