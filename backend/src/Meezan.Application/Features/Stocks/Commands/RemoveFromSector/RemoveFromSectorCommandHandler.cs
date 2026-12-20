using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.DTOs;

namespace Meezan.Application.Features.Stocks.Commands.RemoveFromSector;

public sealed class RemoveFromSectorCommandHandler : IRequestHandler<RemoveFromSectorCommand, ApiResponse<StockManagementItemDto>>
{
    private readonly IStockRepository _stockRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IIndexStaticCache _indexCache;
    private readonly ISectorDailyService _sectorDailyService;

    public RemoveFromSectorCommandHandler(
        IStockRepository stockRepository,
        IUnitOfWork unitOfWork,
        IIndexStaticCache indexCache,
        ISectorDailyService sectorDailyService)
    {
        _stockRepository = stockRepository;
        _unitOfWork = unitOfWork;
        _indexCache = indexCache;
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<StockManagementItemDto>> Handle(RemoveFromSectorCommand request, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByIdAsync(request.StockId, cancellationToken);
        if (stock is null)
        {
            return ApiResponse<StockManagementItemDto>.NotFound($"Stock with Id {request.StockId} not found.");
        }

        var oldSectorId = stock.SectorId;

        stock.SectorId = null;
        stock.Sector = null;
        stock.IsManual = false;
        stock.UpdatedAt = DateTime.UtcNow;

        await _stockRepository.UpdateAsync(stock, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate Sectoral-Indices cache so membership updates immediately
        await _indexCache.InvalidateAsync("SECTORAL-INDICES", cancellationToken);

        if (oldSectorId.HasValue)
        {
            try
            {
                await _sectorDailyService.RecalculateSectorsAsync(
                    new List<int> { oldSectorId.Value },
                    "StockRemoveFromSector",
                    cancellationToken);
            }
            catch
            {
                // Non-blocking
            }
        }

        return ApiResponse<StockManagementItemDto>.Success(new StockManagementItemDto(
            stock.Id, stock.Ticker, stock.NameAr, stock.NameEn,
            null, null, null, stock.IsManual, stock.IsActive));
    }
}
