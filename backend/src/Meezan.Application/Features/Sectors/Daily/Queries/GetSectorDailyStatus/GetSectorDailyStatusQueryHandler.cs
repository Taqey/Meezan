using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Queries.GetSectorDailyStatus;

public sealed class GetSectorDailyStatusQueryHandler
    : IRequestHandler<GetSectorDailyStatusQuery, ApiResponse<SectorDailyStatusDto>>
{
    private readonly ISectorDailyService _sectorDailyService;

    public GetSectorDailyStatusQueryHandler(ISectorDailyService sectorDailyService)
    {
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<SectorDailyStatusDto>> Handle(
        GetSectorDailyStatusQuery request,
        CancellationToken cancellationToken)
    {
        var usdRate = await _sectorDailyService.GetUsdEgpRateAsync(cancellationToken);
        var weightingMethod = await _sectorDailyService.GetWeightingMethodAsync(cancellationToken);
        var externalPull = await _sectorDailyService.IsExternalSectorPullEnabledAsync(cancellationToken);
        var latestRows = await _sectorDailyService.GetLatestPerSectorAsync(cancellationToken);

        var latestTradingDate = latestRows.Select(r => (DateOnly?)r.TradingDate).Max();
        var lastComputedAt = latestRows.Select(r => (DateTime?)r.ComputedAt).Max();

        var sectors = latestRows.Select(s => new SectorDailyItemStatusDto(
            s.SectorId,
            s.TradingDate,
            s.ChangePct,
            s.TotalMarketCap,
            s.CoveragePct,
            s.Approximate,
            s.StocksUsed,
            s.StocksTotal,
            s.Advancers,
            s.Decliners,
            s.Unchanged,
            s.ShareOfWeightRose,
            s.MethodUsed,
            s.TopContributorsJson,
            s.ComputedAt)).ToList();

        return ApiResponse<SectorDailyStatusDto>.Success(new SectorDailyStatusDto(
            usdRate,
            weightingMethod,
            externalPull,
            externalPull ? "يعمل" : "متوقف",
            latestTradingDate,
            lastComputedAt,
            latestRows.Count,
            sectors));
    }
}
