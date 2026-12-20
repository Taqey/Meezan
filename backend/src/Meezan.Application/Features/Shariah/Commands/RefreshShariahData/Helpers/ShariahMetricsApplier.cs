using Meezan.Application.Common.Models.Stocks;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Shariah.Commands.RefreshShariahData.Helpers;

public static class ShariahMetricsApplier
{
    public static StockShariahMetrics CreateMetrics(int stockId, ExternalStockMergedDto item, DateTime now)
    {
        return new StockShariahMetrics
        {
            StockId = stockId,
            Zakat = item.Zakat,
            SpHaramEarningPercentage = item.SpHaramEarningPercentage,
            AaoifiHaramEarningPerShare = item.AaoifiHaramEarningPerShare,
            HaramEarningsPercentage = item.HaramEarningsPercentage,
            LoansPercentage = item.LoansPercentage,
            FairValueValuation = item.FairValueValuation,
            BookValue = item.BookValue,
            Profit = item.Profit,
            Dividend = item.Dividend,
            DividendType = item.DividendType,
            CoreActivityCompliant = item.CoreActivityCompliant,
            CashLiquidityCompliant = item.CashLiquidityCompliant,
            HaramInvestmentsCompliant = item.HaramInvestmentsCompliant,
            CategoryEn = item.Category,
            CategoryAr = item.CategoryAr,
            SourceUpdatedAt = item.UpdatedAt ?? item.LastUpdated,
            FetchedAt = now
        };
    }

    public static void ApplyFeedValuesPreservingOverrides(
        StockShariahMetrics metrics,
        ExternalStockMergedDto item,
        DateTime now)
    {
        metrics.Zakat = item.Zakat;
        metrics.SpHaramEarningPercentage = item.SpHaramEarningPercentage;
        metrics.AaoifiHaramEarningPerShare = item.AaoifiHaramEarningPerShare;

        if (!metrics.HaramRevenuePercentageOverride.HasValue)
            metrics.HaramEarningsPercentage = item.HaramEarningsPercentage;
        if (!metrics.LoansPercentageOverride.HasValue)
            metrics.LoansPercentage = item.LoansPercentage;

        metrics.FairValueValuation = item.FairValueValuation;
        metrics.BookValue = item.BookValue;
        metrics.Profit = item.Profit;
        metrics.Dividend = item.Dividend;
        metrics.DividendType = item.DividendType;

        if (!metrics.CoreActivityCompliantOverride.HasValue)
            metrics.CoreActivityCompliant = item.CoreActivityCompliant;

        metrics.CashLiquidityCompliant = item.CashLiquidityCompliant;
        metrics.HaramInvestmentsCompliant = item.HaramInvestmentsCompliant;

        if (string.IsNullOrWhiteSpace(metrics.CategoryEnOverride))
            metrics.CategoryEn = item.Category;
        if (string.IsNullOrWhiteSpace(metrics.CategoryArOverride))
            metrics.CategoryAr = item.CategoryAr;

        metrics.SourceUpdatedAt = item.UpdatedAt ?? item.LastUpdated;
        metrics.FetchedAt = now;
    }
}
