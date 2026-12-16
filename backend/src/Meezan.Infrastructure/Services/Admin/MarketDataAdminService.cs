using Dapper;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Sectors;
using Meezan.Application.Common.Results;
using Meezan.Application.Features.Scraping.Services;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Services.Admin;

public sealed class MarketDataAdminService : IMarketDataAdminService
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly ApplicationDbContext _context;
    private readonly ISectorDailyService _sectorDailyService;

    public MarketDataAdminService(
        ISqlConnectionFactory connectionFactory,
        ApplicationDbContext context,
        ISectorDailyService sectorDailyService)
    {
        _connectionFactory = connectionFactory;
        _context = context;
        _sectorDailyService = sectorDailyService;
    }

    public async Task<IReadOnlyList<AdminStockLookupItem>> GetAllStocksForLookupAsync(CancellationToken ct = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
        const string sql = "SELECT Ticker, NameAr, NameEn FROM Stocks ORDER BY Ticker";
        var rows = await conn.QueryAsync<AdminStockLookupItem>(new CommandDefinition(sql, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<IReadOnlyList<StockDataStatusItem>> GetAllDataStatusesAsync(CancellationToken ct = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
        const string sql = "SELECT Ticker, NameAr, NameEn, DataStatus, UpdatedAt FROM Stocks ORDER BY DataStatus, Ticker";
        var rows = await conn.QueryAsync<DataStatusRow>(new CommandDefinition(sql, cancellationToken: ct));
        return rows.Select(r => new StockDataStatusItem(
            r.Ticker,
            r.NameAr,
            r.NameEn,
            ((StockDataStatus)r.DataStatus).ToString(),
            r.UpdatedAt)).ToList();
    }

    public async Task<Result<StockDataStatusItem>> UpdateDataStatusAsync(string ticker, string dataStatus, CancellationToken ct = default)
    {
        if (!Enum.TryParse<StockDataStatus>(dataStatus, ignoreCase: true, out var newStatus))
        {
            return Result.Failure<StockDataStatusItem>(Error.Validation("MarketData.InvalidStatus",
                $"Invalid DataStatus '{dataStatus}'. Valid values: Active, IncompleteNoData, Suspended."));
        }

        var stock = await _context.Stocks
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), ct);

        if (stock is null)
            return Result.Failure<StockDataStatusItem>(Error.NotFound("Stock.NotFound", "Stock not found."));

        stock.DataStatus = newStatus;
        stock.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        return Result.Success(new StockDataStatusItem(stock.Ticker, stock.NameAr, stock.NameEn, stock.DataStatus.ToString(), stock.UpdatedAt));
    }

    public async Task<Result<ManualMarketDataUpdateResponse>> UpdateMarketDataAsync(
        string ticker, ManualMarketDataUpdateRequest request, CancellationToken ct = default)
    {
        var stock = await _context.Stocks
            .Include(s => s.MarketData)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), ct);

        if (stock is null)
            return Result.Failure<ManualMarketDataUpdateResponse>(Error.NotFound("Stock.NotFound", "Stock not found."));

        var now = DateTime.UtcNow;
        var marketData = stock.MarketData;
        if (marketData is null)
        {
            marketData = new StockMarketData { StockId = stock.Id, FetchedAt = now };
            await _context.StockMarketData.AddAsync(marketData, ct);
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
                        s.MarketData!.PbRatio))
                    .ToListAsync(ct);

                var mediansDict = FairValueCalculator.ComputeSectorMedians(peers);
                mediansDict.TryGetValue(stock.SectorId.Value, out sectorMedians);
            }

            var inputValues = new FairValueCalculator.ScrapedMarketDataValues(
                Eps: marketData.Eps,
                PeRatio: marketData.PeRatio,
                BookValue: marketData.BookValue,
                PbRatio: marketData.PbRatio);

            var grahamResult = FairValueCalculator.ComputeGrahamOnly(inputValues, marketData.ClosingPrice);
            var individualMethods = FairValueCalculator.ComputeIndividualMethods(inputValues, sectorMedians, stock.SectorId);
            calculatedFairValue = grahamResult.FairValue;

            var existingFv = await _context.StockFairValues
                .Include(fv => fv.Methods)
                .FirstOrDefaultAsync(fv => fv.StockId == stock.Id, ct);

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
                await _context.StockFairValues.AddAsync(existingFv, ct);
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

        await _context.SaveChangesAsync(ct);

        if (stock.SectorId.HasValue)
        {
            try
            {
                await _sectorDailyService.RecalculateSectorsAsync(
                    affectedSectorIds: new List<int> { stock.SectorId.Value },
                    reason: "AdminMarketDataUpdate",
                    ct: ct);
            }
            catch
            {
            }
        }

        return Result.Success(new ManualMarketDataUpdateResponse(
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
            return null;

        return Math.Round(numerator.Value / denominator.Value, 4, MidpointRounding.AwayFromZero);
    }

    private sealed class DataStatusRow
    {
        public string Ticker { get; set; } = string.Empty;
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public int DataStatus { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
