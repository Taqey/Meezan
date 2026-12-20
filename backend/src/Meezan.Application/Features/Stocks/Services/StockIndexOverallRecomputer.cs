using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Stocks.Services;

public static class StockIndexOverallRecomputer
{
    public static async Task RecomputeOverallAsync(
        int stockId,
        bool isShariahIndexMember,
        IShariahComplianceRepository complianceRepository,
        IStockShariahMetricsRepository metricsRepository,
        IShariahSourceOpinionRepository opinionRepository,
        CancellationToken cancellationToken)
    {
        try
        {
            var compliance = await complianceRepository.GetByStockIdAsync(stockId, cancellationToken);
            var metrics = await metricsRepository.GetByStockIdAsync(stockId, cancellationToken);
            if (compliance == null)
            {
                if (!isShariahIndexMember) return;
                var now = DateTime.UtcNow;
                compliance = new ShariahCompliance
                {
                    StockId = stockId,
                    Status = ShariahStatus.Pending,
                    HasShariahBoard = false,
                    LastCheckedAt = now,
                    UpdatedAt = now
                };
                if (metrics != null)
                {
                    var halal = ShariahVerdictService.ComputeForStock(metrics, compliance);
                    ShariahVerdictService.TryApplyHalal(compliance, halal);
                }
                await complianceRepository.AddAsync(compliance, cancellationToken);
            }
            else
            {
                if (compliance.HalalStatus == null && metrics != null)
                {
                    var halal = ShariahVerdictService.ComputeForStock(metrics, compliance);
                    ShariahVerdictService.TryApplyHalal(compliance, halal);
                }
                complianceRepository.Update(compliance);
            }

            var opinions = await opinionRepository.GetByStockIdAsync(stockId, cancellationToken);
            ShariahVerdictService.ApplyOverall(
                compliance, metrics?.EffectiveCoreActivityCompliant, opinions, isShariahIndexMember);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Verdict] overall recompute failed for stock {stockId} ({ex.Message}); keeping previous stored value.");
        }
    }
}
