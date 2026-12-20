using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.RemovalCandidates.DTOs;
using Meezan.Application.Features.Stocks.RemovalCandidates.Services;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ReactivateStocks;

public sealed class ReactivateStocksCommandHandler : IRequestHandler<ReactivateStocksCommand, ApiResponse<ReactivateSelectedResultDto>>
{
    private readonly IStockRepository _stockRepository;
    private readonly ISectorDailyService _sectorDailyService;

    public ReactivateStocksCommandHandler(IStockRepository stockRepository, ISectorDailyService sectorDailyService)
    {
        _stockRepository = stockRepository;
        _sectorDailyService = sectorDailyService;
    }

    public async Task<ApiResponse<ReactivateSelectedResultDto>> Handle(ReactivateStocksCommand request, CancellationToken cancellationToken)
    {
        var tickers = StockTickerListNormalizer.Normalize(request.Tickers);
        if (tickers.Count == 0)
        {
            return ApiResponse<ReactivateSelectedResultDto>.Failure("No tickers supplied.");
        }

        var reactivated = new List<string>();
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

            if (!stock.IsActive)
            {
                await _stockRepository.ReactivateAsync(stock.Id, cancellationToken);
                if (stock.SectorId.HasValue)
                {
                    affectedSectorIds.Add(stock.SectorId.Value);
                }
            }

            reactivated.Add(stock.Ticker);
        }

        if (affectedSectorIds.Count > 0)
        {
            try
            {
                await _sectorDailyService.RecalculateSectorsAsync(
                    affectedSectorIds.ToList(),
                    "ReactivateSelected",
                    cancellationToken);
            }
            catch
            {
                // Proceed without failing the reactivate response
            }
        }

        return ApiResponse<ReactivateSelectedResultDto>.Success(new ReactivateSelectedResultDto(
            Message: $"Reactivated {reactivated.Count} stock(s) (IsActive = true).",
            Reactivated: reactivated,
            NotFound: notFound));
    }
}
