using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.RemovalCandidates.DTOs;
using Meezan.Application.Features.Stocks.RemovalCandidates.Services;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ConfirmStockRemovals;

public sealed class ConfirmStockRemovalsCommandHandler : IRequestHandler<ConfirmStockRemovalsCommand, ApiResponse<ConfirmRemovalsResultDto>>
{
    private readonly IStockRepository _stockRepository;
    private readonly ISectorDailyService _sectorDailyService;

    public ConfirmStockRemovalsCommandHandler(IStockRepository stockRepository, ISectorDailyService sectorDailyService)
    {
        _stockRepository = stockRepository;
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<ConfirmRemovalsResultDto>> Handle(ConfirmStockRemovalsCommand request, CancellationToken cancellationToken)
    {
        var tickers = StockTickerListNormalizer.Normalize(request.Tickers);
        if (tickers.Count == 0)
        {
            return ApiResponse<ConfirmRemovalsResultDto>.Failure("No tickers supplied.");
        }

        var confirmed = new List<string>();
        var notFound = new List<string>();
        var affectedSectorIds = new HashSet<int>();

        foreach (var ticker in tickers)
        {
            var stock = await _stockRepository.GetByTickerIncludingInactiveAsync(ticker, cancellationToken);
            if (stock is null)
            {
                notFound.Add(ticker);
                continue;
            }

            if (stock.IsActive)
            {
                await _stockRepository.DeactivateAsync(
                    stock.Id,
                    request.Reason ?? "Confirmed by operator via removal-candidates checklist",
                    cancellationToken);

                if (stock.SectorId.HasValue)
                {
                    affectedSectorIds.Add(stock.SectorId.Value);
                }
            }

            confirmed.Add(stock.Ticker);
        }

        if (affectedSectorIds.Count > 0)
        {
            try
            {
                await _sectorDailyService.RecalculateSectorsAsync(
                    affectedSectorIds.ToList(),
                    "ConfirmRemovalsDeactivate",
                    cancellationToken);
            }
            catch
            {
                // Proceed without failing the deactivation response
            }
        }

        return ApiResponse<ConfirmRemovalsResultDto>.Success(new ConfirmRemovalsResultDto(
            Message: $"Deactivated {confirmed.Count} stock(s). Rows retained with IsActive = false.",
            Confirmed: confirmed,
            NotFound: notFound));
    }
}
