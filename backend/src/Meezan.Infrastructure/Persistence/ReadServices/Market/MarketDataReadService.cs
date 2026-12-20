using Meezan.Application.Common.Interfaces.ReadServices.Market;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Services.Market;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Application.Features.Scraping.DTOs;
using Meezan.Application.Features.Stocks.Queries.GetStock.Helpers;
using Meezan.Application.Features.Scraping.Services;

namespace Meezan.Infrastructure.Persistence.ReadServices.Market;

public sealed class MarketDataReadService : IMarketDataReadService
{
    private readonly IStockRepository _stockRepo;
    private readonly IStockMarketDataRepository _mdRepo;
    private readonly IStockFairValueRepository _fvRepo;

    public MarketDataReadService(
        IStockRepository stockRepo,
        IStockMarketDataRepository mdRepo,
        IStockFairValueRepository fvRepo)
    {
        _stockRepo = stockRepo;
        _mdRepo = mdRepo;
        _fvRepo = fvRepo;
    }

    public async Task<ApiResponse<MarketDataDto>> GetMarketDataAsync(
        string ticker,
        CancellationToken cancellationToken = default)
    {
        var stock = await _stockRepo.GetByTickerWithFullDetailsAsync(ticker.ToUpperInvariant(), cancellationToken);
        if (stock is null) return ApiResponse<MarketDataDto>.NotFound("Stock not found.");

        var md = stock.MarketData ?? await _mdRepo.GetByStockIdAsync(stock.Id, cancellationToken);

        var activityCompliant = stock.ShariahMetrics?.EffectiveCoreActivityCompliant;
        var activityNonCompliant = activityCompliant == false;
        var activityClassification = stock.ShariahMetrics?.EffectiveCategoryAr ?? stock.ShariahMetrics?.EffectiveCategoryEn;

        var effectiveStatus = ShariahStatusResolver.EffectiveStatus(
            stock.ShariahCompliance,
            stock.ShariahMetrics,
            stock.ShariahSourceOpinions,
            isShariahIndexMember: stock.IndexConstituents.Any(ic =>
                ic.Index != null && ShariahStatusResolver.IsShariahIndexCode(ic.Index.Code)));

        var hasBoard = ShariahBoardDetector.IsBoardGoverned(
            stock.ShariahCompliance,
            stock.ShariahSourceOpinions);
        var boardNote = ShariahBoardDetector.NoteFor(hasBoard);

        if (md is null)
        {
            if (stock.ShariahCompliance is null && stock.ShariahSourceOpinions.Count == 0)
                return ApiResponse<MarketDataDto>.NotFound("Stock not found.");

            var partialOpinions = StockShariahMetricsMapper.BuildOpinionDtos(
                hasBoard || activityNonCompliant,
                stock.ShariahSourceOpinions);
            var partialMetrics = hasBoard || activityNonCompliant
                ? null
                : StockShariahMetricsMapper.BuildMetricsDto(stock.ShariahMetrics);
            var partialReason = StockShariahMetricsMapper.ResolveUnavailableReason(
                hasBoard, activityNonCompliant, stock.ShariahMetrics, partialMetrics);

            return ApiResponse<MarketDataDto>.Success(new MarketDataDto(
                Ticker: stock.Ticker,
                NameAr: stock.NameAr,
                NameEn: stock.NameEn,
                SectorNameAr: stock.Sector?.NameAr,
                SectorNameEn: stock.Sector?.NameEn,
                SectorId: stock.SectorId,
                Indices: stock.IndexConstituents
                    .Where(ic => ic.Index != null)
                    .Select(ic => new IndexInStockDto(ic.Index!.Code, ic.Index.NameAr, ic.Index.NameEn, ic.Weight))
                    .ToList(),
                ShariahStatus: effectiveStatus?.ToString(),
                ShariahPct: hasBoard || activityNonCompliant ? null : stock.ShariahCompliance?.Pct,
                ShariahOpinions: partialOpinions,
                HasMarketData: false,
                NominalValue: null, MarketValue: null, BookValue: null, PbRatio: null,
                Eps: null, PeRatio: null, Currency: null, High: null, Low: null, Open: null,
                ClosingPrice: null, SourceLastUpdateText: null, FetchedAt: null,
                FairValue: null, PriceComparison: null, FairValueDiff: null,
                FairValueDiffPct: null, MethodsUsedCount: null, MethodsExcludedCount: null,
                ValuationConfidence: null, FairValueMethods: null,
                ShariahMetrics: partialMetrics,
                HasShariahBoard: hasBoard,
                ShariahBoardNote: boardNote,
                ActivityCompliant: activityCompliant,
                ActivityClassification: activityClassification,
                ShariahMetricsUnavailableReason: partialReason,
                SectorWeight: null,
                IsSectorWeightCapped: null,
                SectorCappingFactor: null,
                ViaScholarsOnly: stock.ShariahCompliance?.ViaScholarsOnly ?? false,
                VerdictDetailsJson: stock.ShariahCompliance?.VerdictDetailsJson,
                HalalStatus: stock.ShariahCompliance?.HalalStatus?.ToString(),
                VerdictSource: stock.ShariahCompliance?.VerdictSource));
        }

        var fv = stock.FairValue ?? await _fvRepo.GetByStockIdAsync(stock.Id, cancellationToken);
        List<FairValueMethodDto>? methodDtos = fv?.Methods is { Count: > 0 }
            ? fv.Methods.Select(m => new FairValueMethodDto(m.MethodName, m.EstimatedValue, m.IsOutlier)).ToList()
            : null;

        decimal? calculatedSectorWeight = null;
        bool? isSectorWeightCapped = null;
        decimal? sectorCappingFactor = null;

        if (stock.SectorId.HasValue)
        {
            var sectorStocks = await _stockRepo.GetStocksBySectorIdAsync(stock.SectorId.Value, cancellationToken);
            var inputs = sectorStocks.Select(s => new SectorStockWeightInput(
                s.Id,
                s.Ticker,
                s.MarketData?.MarketValue,
                s.MarketData?.Currency));

            var calcResult = SectorWeightCalculator.Calculate(stock.SectorId.Value, inputs);
            var stockWeightResult = calcResult.StockWeights.FirstOrDefault(w =>
                w.Ticker.Equals(stock.Ticker, StringComparison.OrdinalIgnoreCase));
            if (stockWeightResult != null)
            {
                calculatedSectorWeight = stockWeightResult.FinalWeight;
                isSectorWeightCapped = stockWeightResult.IsCapped;
                sectorCappingFactor = stockWeightResult.CappingFactor;
            }
        }

        var indices = stock.IndexConstituents
            .Where(ic => ic.Index != null)
            .Select(ic =>
            {
                bool isSectoral = string.Equals(ic.Index!.Code, "Sectoral-Indices", StringComparison.OrdinalIgnoreCase);
                return new IndexInStockDto(
                    ic.Index!.Code,
                    ic.Index.NameAr,
                    ic.Index.NameEn,
                    isSectoral ? calculatedSectorWeight : ic.Weight,
                    isSectoral ? isSectorWeightCapped : null,
                    isSectoral ? sectorCappingFactor : null);
            })
            .ToList();

        var opinions = StockShariahMetricsMapper.BuildOpinionDtos(
            hasBoard || activityNonCompliant,
            stock.ShariahSourceOpinions);
        var metricsDto = hasBoard || activityNonCompliant
            ? null
            : StockShariahMetricsMapper.BuildMetricsDto(stock.ShariahMetrics);
        var metricsReason = StockShariahMetricsMapper.ResolveUnavailableReason(
            hasBoard, activityNonCompliant, stock.ShariahMetrics, metricsDto);
        var upside = FairValueCalculator.ComputePremium(fv?.FairValue, md.ClosingPrice);

        return ApiResponse<MarketDataDto>.Success(new MarketDataDto(
            Ticker: stock.Ticker,
            NameAr: stock.NameAr,
            NameEn: stock.NameEn,
            SectorNameAr: stock.Sector?.NameAr,
            SectorNameEn: stock.Sector?.NameEn,
            SectorId: stock.SectorId,
            Indices: indices,
            ShariahStatus: effectiveStatus?.ToString(),
            ShariahPct: hasBoard || activityNonCompliant ? null : stock.ShariahCompliance?.Pct,
            ShariahOpinions: opinions,
            HasMarketData: true,
            NominalValue: md.NominalValue,
            MarketValue: md.MarketValue,
            BookValue: md.BookValue,
            PbRatio: md.PbRatio,
            Eps: md.Eps,
            PeRatio: md.PeRatio,
            SharesOutstanding: md.SharesOutstanding,
            EarningsGrowthRate: md.EarningsGrowthRate,
            EpsGrowthRate: md.EpsGrowthRate,
            FreeCashFlow: md.FreeCashFlow,
            Currency: md.Currency,
            High: md.High,
            Low: md.Low,
            Open: md.Open,
            ClosingPrice: md.ClosingPrice,
            SourceLastUpdateText: md.SourceLastUpdateText,
            FetchedAt: md.FetchedAt,
            FairValue: fv?.FairValue,
            PriceComparison: upside.Comparison.ToString(),
            FairValueDiff: upside.DiffAbs,
            FairValueDiffPct: upside.DiffPct,
            MethodsUsedCount: fv?.MethodsUsedCount,
            MethodsExcludedCount: fv?.MethodsExcludedCount,
            ValuationConfidence: fv?.Confidence.ToString(),
            FairValueMethods: methodDtos,
            ShariahMetrics: metricsDto,
            HasShariahBoard: hasBoard,
            ShariahBoardNote: boardNote,
            ActivityCompliant: activityCompliant,
            ActivityClassification: activityClassification,
            ShariahMetricsUnavailableReason: metricsReason,
            SectorWeight: calculatedSectorWeight,
            IsSectorWeightCapped: isSectorWeightCapped,
            SectorCappingFactor: sectorCappingFactor,
            ViaScholarsOnly: stock.ShariahCompliance?.ViaScholarsOnly ?? false,
            VerdictDetailsJson: stock.ShariahCompliance?.VerdictDetailsJson,
            HalalStatus: stock.ShariahCompliance?.HalalStatus?.ToString(),
            VerdictSource: stock.ShariahCompliance?.VerdictSource));
    }
}
