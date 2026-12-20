using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Commands.UpdateSectorDailyConfig;

public sealed class UpdateSectorDailyConfigCommandHandler
    : IRequestHandler<UpdateSectorDailyConfigCommand, ApiResponse<UpdateSectorDailyConfigResultDto>>
{
    private readonly ISectorDailyService _sectorDailyService;

    public UpdateSectorDailyConfigCommandHandler(ISectorDailyService sectorDailyService)
    {
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<UpdateSectorDailyConfigResultDto>> Handle(
        UpdateSectorDailyConfigCommand request,
        CancellationToken cancellationToken)
    {
        var needsRecalculate = false;

        if (request.UsdEgpRate.HasValue && request.UsdEgpRate.Value > 0)
        {
            await _sectorDailyService.SetUsdEgpRateAsync(request.UsdEgpRate.Value, cancellationToken);
            needsRecalculate = true;
        }

        if (!string.IsNullOrWhiteSpace(request.WeightingMethod))
        {
            await _sectorDailyService.SetWeightingMethodAsync(request.WeightingMethod, cancellationToken);
            needsRecalculate = true;
        }

        if (request.ExternalSectorPullEnabled.HasValue)
        {
            await _sectorDailyService.SetExternalSectorPullEnabledAsync(
                request.ExternalSectorPullEnabled.Value,
                cancellationToken);
        }

        if (needsRecalculate)
        {
            await _sectorDailyService.RecalculateSectorsAsync(
                affectedSectorIds: null,
                reason: "AdminConfigUpdate",
                ct: cancellationToken);
        }

        return ApiResponse<UpdateSectorDailyConfigResultDto>.Success(new UpdateSectorDailyConfigResultDto(
            true,
            needsRecalculate,
            await _sectorDailyService.GetUsdEgpRateAsync(cancellationToken),
            await _sectorDailyService.GetWeightingMethodAsync(cancellationToken),
            await _sectorDailyService.IsExternalSectorPullEnabledAsync(cancellationToken)));
    }
}
