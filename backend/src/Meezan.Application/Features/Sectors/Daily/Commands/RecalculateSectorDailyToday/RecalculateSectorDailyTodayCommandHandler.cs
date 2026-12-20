using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Commands.RecalculateSectorDailyToday;

public sealed class RecalculateSectorDailyTodayCommandHandler
    : IRequestHandler<RecalculateSectorDailyTodayCommand, ApiResponse<RecalculateSectorDailyResultDto>>
{
    private readonly ISectorDailyService _sectorDailyService;

    public RecalculateSectorDailyTodayCommandHandler(ISectorDailyService sectorDailyService)
    {
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<RecalculateSectorDailyResultDto>> Handle(
        RecalculateSectorDailyTodayCommand request,
        CancellationToken cancellationToken)
    {
        var rows = await _sectorDailyService.RecalculateSectorsAsync(
            affectedSectorIds: null,
            reason: "AdminManualToday",
            ct: cancellationToken);

        return ApiResponse<RecalculateSectorDailyResultDto>.Success(new RecalculateSectorDailyResultDto(
            true,
            rows.Count,
            rows.FirstOrDefault()?.TradingDate,
            rows.FirstOrDefault()?.ComputedAt));
    }
}
