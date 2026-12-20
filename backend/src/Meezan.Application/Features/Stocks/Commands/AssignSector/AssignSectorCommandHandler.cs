using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.DTOs;

namespace Meezan.Application.Features.Stocks.Commands.AssignSector;

public sealed class AssignSectorCommandHandler : IRequestHandler<AssignSectorCommand, ApiResponse<StockManagementItemDto>>
{
    private readonly IStockRepository _stockRepository;
    private readonly ISectorRepository _sectorRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIndexStaticCache _indexCache;
    private readonly ISectorDailyService _sectorDailyService;

    public AssignSectorCommandHandler(
        IStockRepository stockRepository,
        ISectorRepository sectorRepository,
        IUnitOfWork unitOfWork,
        IIndexStaticCache indexCache,
        ISectorDailyService sectorDailyService)
    {
        _stockRepository = stockRepository;
        _sectorRepository = sectorRepository;
        _unitOfWork = unitOfWork;
        _indexCache = indexCache;
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<StockManagementItemDto>> Handle(AssignSectorCommand request, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByIdWithSectorAsync(request.StockId, cancellationToken);
        if (stock is null)
        {
            return ApiResponse<StockManagementItemDto>.NotFound($"Stock with Id {request.StockId} not found.");
        }

        var sector = await _sectorRepository.GetByIdAsync(request.SectorId, cancellationToken);
        if (sector is null)
        {
            return ApiResponse<StockManagementItemDto>.Failure($"Sector with Id {request.SectorId} does not exist.");
        }

        var oldSectorId = stock.SectorId;

        stock.SectorId = sector.Id;
        stock.Sector = sector;
        stock.IsManual = true;
        stock.UpdatedAt = DateTime.UtcNow;

        await _stockRepository.UpdateAsync(stock, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate Sectoral-Indices cache so membership updates immediately
        await _indexCache.InvalidateAsync("SECTORAL-INDICES", cancellationToken);

        // Automatically recalculate affected sector(s) for the latest trading date
        var affectedSectorIds = new List<int> { sector.Id };
        if (oldSectorId.HasValue && oldSectorId.Value != sector.Id)
        {
            affectedSectorIds.Add(oldSectorId.Value);
        }

        try
        {
            await _sectorDailyService.RecalculateSectorsAsync(
                affectedSectorIds,
                "StockAssignSector",
                cancellationToken);
        }
        catch
        {
            // Non-blocking
        }

        return ApiResponse<StockManagementItemDto>.Success(new StockManagementItemDto(
            stock.Id, stock.Ticker, stock.NameAr, stock.NameEn,
            stock.SectorId, sector.NameAr, sector.NameEn,
            stock.IsManual, stock.IsActive));
    }
}
