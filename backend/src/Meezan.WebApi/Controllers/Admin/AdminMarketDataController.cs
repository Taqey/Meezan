using Meezan.WebApi.Models.Admin;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Features.Scraping.Services;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/market-data")]
[Authorize(Roles = "Admin")]
public class AdminMarketDataController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    private readonly ISectorDailyService _sectorDailyService;

    public AdminMarketDataController(ApplicationDbContext context, ISectorDailyService sectorDailyService)
    {
        _context = context;
        _sectorDailyService = sectorDailyService;
    }

    // -- Existing endpoints -----------------------------------------------------

    [HttpGet("stocks")]
    [ProducesResponseType(typeof(List<AdminStockLookupItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllStocksForLookup(CancellationToken cancellationToken)
    {
        var list = await _context.Stocks
            .AsNoTracking()
            .OrderBy(s => s.Ticker)
            .Select(s => new AdminStockLookupItem(s.Ticker, s.NameAr, s.NameEn))
            .ToListAsync(cancellationToken);

        return Ok(list);
    }

    /// <summary>
    /// Lists all stocks with their current DataStatus.
    /// Useful for monitoring which stocks have been auto-flagged as IncompleteNoData.
    /// </summary>
    [HttpGet("data-status")]
    [ProducesResponseType(typeof(List<StockDataStatusItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllDataStatuses(CancellationToken cancellationToken)
    {
        var list = await _context.Stocks
            .AsNoTracking()
            .OrderBy(s => s.DataStatus)
            .ThenBy(s => s.Ticker)
            .Select(s => new StockDataStatusItem(s.Ticker, s.NameAr, s.NameEn, s.DataStatus.ToString(), s.UpdatedAt))
            .ToListAsync(cancellationToken);

        return Ok(list);
    }

    /// <summary>
    /// Manually override a stock's DataStatus.
    /// Use this to re-activate a stock (Active), mark it as suspended (Suspended),
    /// or force-flag it as incomplete (IncompleteNoData).
    /// Valid values: Active, IncompleteNoData, Suspended.
    /// </summary>
    [HttpPatch("{ticker}/data-status")]
    [ProducesResponseType(typeof(StockDataStatusItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDataStatus(
        [FromRoute] string ticker,
        [FromBody] UpdateDataStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<StockDataStatus>(request.DataStatus, ignoreCase: true, out var newStatus))
        {
            return BadRequest($"Invalid DataStatus '{request.DataStatus}'. Valid values: Active, IncompleteNoData, Suspended.");
        }

        var stock = await _context.Stocks
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);

        if (stock is null)
            return NotFound();

        stock.DataStatus = newStatus;
        stock.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(new StockDataStatusItem(stock.Ticker, stock.NameAr, stock.NameEn, stock.DataStatus.ToString(), stock.UpdatedAt));
    }

    [HttpPatch("{ticker}")]
    [ProducesResponseType(typeof(ManualMarketDataUpdateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMarketData(
        [FromRoute] string ticker,
        [FromBody] ManualMarketDataUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var stock = await _context.Stocks
            .Include(s => s.MarketData)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);

        if (stock is null)
        {
            return NotFound();
        }

        var now = DateTime.UtcNow;
        var marketData = stock.MarketData;
        if (marketData is null)
        {
            marketData = new StockMarketData
            {
                StockId = stock.Id,
                FetchedAt = now
            };
            await _context.StockMarketData.AddAsync(marketData, cancellationToken);
        }

        if (request.NominalValue.HasValue) marketData.NominalValue = request.NominalValue;
        if (request.BookValue.HasValue) marketData.BookValue = request.BookValue;
        if (request.Eps.HasValue) marketData.Eps = request.Eps;
        if (request.PeRatio.HasValue) marketData.PeRatio = request.PeRatio;
        if (request.PbRatio.HasValue) marketData.PbRatio = request.PbRatio;
        if (request.EarningsGrowthRate.HasValue) marketData.EarningsGrowthRate = request.EarningsGrowthRate;
        if (request.EpsGrowthRate.HasValue) marketData.EpsGrowthRate = request.EpsGrowthRate;
        if (request.FreeCashFlow.HasValue) marketData.FreeCashFlow = request.FreeCashFlow;
        if (!string.IsNullOrWhiteSpace(request.Currency)) marketData.Currency = request.Currency;

        if (request.High.HasValue) marketData.High = request.High;
        if (request.Low.HasValue) marketData.Low = request.Low;
        if (request.Open.HasValue) marketData.Open = request.Open;
        if (request.ClosingPrice.HasValue) marketData.ClosingPrice = request.ClosingPrice;

        if (request.SharesOutstanding.HasValue)
        {
            marketData.SharesOutstanding = request.SharesOutstanding;
            marketData.IsSharesManual = true;
            if (marketData.ClosingPrice.HasValue && marketData.SharesOutstanding.Value > 0)
            {
                marketData.MarketValue = marketData.ClosingPrice.Value * marketData.SharesOutstanding.Value;
            }
        }
        else if (request.MarketValue.HasValue)
        {
            marketData.MarketValue = request.MarketValue;
        }
        marketData.SourceLastUpdateText = request.SourceLastUpdateText;

        if (request.RecalculateRatios)
        {
            marketData.PeRatio = CalculateRatio(marketData.ClosingPrice, marketData.Eps);
            marketData.PbRatio = CalculateRatio(marketData.ClosingPrice, marketData.BookValue);
        }

        marketData.FetchedAt = now;
        marketData.SlowDataFetchedAt = now;

        // Recalculate Fair Value if valuation inputs exist (Graham only for primary fields)
        decimal? calculatedFairValue = null;
        if (marketData.ClosingPrice.HasValue || marketData.Eps.HasValue || marketData.BookValue.HasValue)
        {
            FairValueCalculator.SectorMedians? sectorMedians = null;
            if (stock.SectorId.HasValue)
            {
                var peers = await _context.Stocks
                    .Where(s => s.SectorId == stock.SectorId.Value && s.Id != stock.Id && s.MarketData != null)
                    .Select(s => new FairValueCalculator.SectorPeerData(
                        s.Id,
                        s.SectorId,
                        s.MarketData!.PeRatio,
                        s.MarketData!.PbRatio
                    ))
                    .ToListAsync(cancellationToken);

                var mediansDict = FairValueCalculator.ComputeSectorMedians(peers);
                mediansDict.TryGetValue(stock.SectorId.Value, out sectorMedians);
            }

            var inputValues = new FairValueCalculator.ScrapedMarketDataValues(
                Eps: marketData.Eps,
                PeRatio: marketData.PeRatio,
                BookValue: marketData.BookValue,
                PbRatio: marketData.PbRatio
            );

            // Graham only for primary fair value
            var grahamResult = FairValueCalculator.ComputeGrahamOnly(inputValues, marketData.ClosingPrice);
            // Individual methods for detail display
            var individualMethods = FairValueCalculator.ComputeIndividualMethods(
                inputValues, sectorMedians, stock.SectorId);

            calculatedFairValue = grahamResult.FairValue;

            var existingFv = await _context.StockFairValues
                .Include(fv => fv.Methods)
                .FirstOrDefaultAsync(fv => fv.StockId == stock.Id, cancellationToken);

            if (existingFv is null)
            {
                existingFv = new StockFairValue
                {
                    StockId = stock.Id,
                    FairValue = grahamResult.FairValue,
                    PriceComparison = grahamResult.Comparison,
                    FairValueDiff = grahamResult.DiffAbs,
                    FairValueDiffPct = grahamResult.DiffPct,
                    MethodsUsedCount = grahamResult.MethodsUsedCount,
                    MethodsExcludedCount = grahamResult.MethodsExcludedCount,
                    Confidence = grahamResult.Confidence,
                    ComputedAt = now
                };
                await _context.StockFairValues.AddAsync(existingFv, cancellationToken);
            }
            else
            {
                existingFv.FairValue = grahamResult.FairValue;
                existingFv.PriceComparison = grahamResult.Comparison;
                existingFv.FairValueDiff = grahamResult.DiffAbs;
                existingFv.FairValueDiffPct = grahamResult.DiffPct;
                existingFv.MethodsUsedCount = grahamResult.MethodsUsedCount;
                existingFv.MethodsExcludedCount = grahamResult.MethodsExcludedCount;
                existingFv.Confidence = grahamResult.Confidence;
                existingFv.ComputedAt = now;

                _context.StockFairValueMethods.RemoveRange(existingFv.Methods);
            }

            existingFv.Methods = individualMethods.Select(m => new StockFairValueMethod
            {
                StockFairValueId = existingFv.Id,
                MethodName = m.Name,
                EstimatedValue = m.Value,
                IsOutlier = m.IsOutlier
            }).ToList();
        }

        await _context.SaveChangesAsync(cancellationToken);

        if (stock.SectorId.HasValue)
        {
            try
            {
                await _sectorDailyService.RecalculateSectorsAsync(
                    affectedSectorIds: new List<int> { stock.SectorId.Value },
                    reason: "AdminMarketDataUpdate",
                    ct: cancellationToken);
            }
            catch
            {
                // Ignore or log
            }
        }

        return Ok(new ManualMarketDataUpdateResponse(
            Ticker: stock.Ticker,
            LiveUpdated: true,
            SlowUpdated: true,
            FetchedAt: marketData.FetchedAt,
            SlowDataFetchedAt: marketData.SlowDataFetchedAt,
            FairValue: calculatedFairValue));
    }

    private static decimal? CalculateRatio(decimal? numerator, decimal? denominator)
    {
        if (!numerator.HasValue || !denominator.HasValue || denominator.Value <= 0)
        {
            return null;
        }

        return Math.Round(numerator.Value / denominator.Value, 4, MidpointRounding.AwayFromZero);
    }
}
