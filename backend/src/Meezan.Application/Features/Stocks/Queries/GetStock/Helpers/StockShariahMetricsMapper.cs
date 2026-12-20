using Meezan.Application.Common.Services.Shariah;
using Meezan.Application.Features.Shariah.DTOs;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Stocks.Queries.GetStock.Helpers;

public static class StockShariahMetricsMapper
{
    /// <summary>
    /// True when the metrics row carries no usable financial-screen inputs at all.
    /// Uses effective values (override wins over feed).
    /// </summary>
    public static bool HasNoRatioData(StockShariahMetrics? sm)
    {
        if (sm is null) return true;
        return sm.EffectiveLoansPercentage == null
            && sm.EffectiveHaramRevenuePercentage == null
            && sm.SpHaramEarningPercentage == null
            && sm.AaoifiHaramEarningPerShare == null;
    }

    /// <summary>
    /// Distinguishes "not applicable" (screens intentionally not applied) from
    /// "not available" (inputs missing): board-governed or activity-non-compliant
    /// -> NOT_CALCULATED; metrics null/empty -> MISSING_FINANCIALS; otherwise null.
    /// </summary>
    public static string? ResolveUnavailableReason(
        bool hasBoard,
        bool activityNonCompliant,
        StockShariahMetrics? sm,
        StockShariahMetricsDto? dto)
    {
        if (dto != null) return null;
        if (hasBoard || activityNonCompliant) return "NOT_CALCULATED";
        return "MISSING_FINANCIALS";
    }

    public static StockShariahMetricsDto? BuildMetricsDto(StockShariahMetrics? sm)
    {
        if (sm is null) return null;
        if (HasNoRatioData(sm)) return null;

        return new StockShariahMetricsDto
        {
            Id = sm.Id,
            StockId = sm.StockId,
            Zakat = sm.Zakat,
            SpHaramEarningPercentage = sm.EffectiveHaramRevenuePercentage,
            AaoifiHaramEarningPerShare = sm.AaoifiHaramEarningPerShare,
            HaramEarningsPercentage = sm.EffectiveHaramRevenuePercentage,
            LoansPercentage = sm.EffectiveLoansPercentage,
            FairValueValuation = sm.FairValueValuation,
            BookValue = sm.BookValue,
            Profit = sm.Profit,
            Dividend = sm.Dividend,
            DividendType = sm.DividendType,
            CoreActivityCompliant = sm.EffectiveCoreActivityCompliant,
            CashLiquidityCompliant = sm.CashLiquidityCompliant,
            HaramInvestmentsCompliant = sm.HaramInvestmentsCompliant,
            CategoryEn = sm.EffectiveCategoryEn,
            CategoryAr = sm.EffectiveCategoryAr,
            SourceUpdatedAt = sm.SourceUpdatedAt,
            FetchedAt = sm.FetchedAt
        };
    }

    public static List<ShariahSourceOpinionDto> BuildOpinionDtos(
        bool suppress,
        IEnumerable<ShariahSourceOpinion> opinions)
    {
        if (suppress) return new List<ShariahSourceOpinionDto>();

        return opinions
            .Select(o => new ShariahSourceOpinionDto
            {
                Id = o.Id,
                StockId = o.StockId,
                SourceKey = o.SourceKey,
                Status = ShariahVerdictService.SanitizeOpinionStatus(o.Status),
                Percentage = o.Percentage,
                Note = o.Note,
                PdfUrl = o.PdfUrl,
                SourceLastUpdated = o.SourceLastUpdated,
                FetchedAt = o.FetchedAt,
                ExtraData = o.ExtraData
            })
            .ToList();
    }
}
