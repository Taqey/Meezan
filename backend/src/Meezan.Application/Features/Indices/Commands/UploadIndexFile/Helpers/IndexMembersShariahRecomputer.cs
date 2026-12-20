using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Indices.Commands.UploadIndexFile.Helpers;

public static class IndexMembersShariahRecomputer
{
    public static async Task RecomputeMembersOverallAsync(
        IShariahComplianceRepository complianceRepository,
        IStockShariahMetricsRepository metricsRepository,
        IShariahSourceOpinionRepository opinionRepository,
        IStockRepository stockRepository,
        HashSet<int> affectedStockIds,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        foreach (var stockId in affectedStockIds)
        {
            try
            {
                var compliance = await complianceRepository.GetByStockIdAsync(stockId, cancellationToken);
                var metrics = await metricsRepository.GetByStockIdAsync(stockId, cancellationToken);
                bool member = await stockRepository.IsShariahIndexMemberAsync(stockId, cancellationToken);
                bool isNewRow = false;
                if (compliance == null)
                {
                    if (!member) continue;
                    compliance = new ShariahCompliance
                    {
                        StockId = stockId,
                        Status = ShariahStatus.Pending,
                        Pct = null,
                        Note = null,
                        HasShariahBoard = false,
                        ViaScholarsOnly = false,
                        VerdictDetailsJson = null,
                        HalalStatus = null,
                        VerdictSource = null,
                        LastCheckedAt = now,
                        UpdatedAt = now
                    };
                    isNewRow = true;
                }

                if (compliance.HalalStatus == null && metrics != null)
                {
                    var halal = ShariahVerdictService.ComputeForStock(metrics, compliance);
                    ShariahVerdictService.TryApplyHalal(compliance, halal);
                }

                var opinions = await opinionRepository.GetByStockIdAsync(stockId, cancellationToken);
                ShariahVerdictService.ApplyOverall(
                    compliance, metrics?.EffectiveCoreActivityCompliant, opinions, member);
                if (isNewRow)
                    await complianceRepository.AddAsync(compliance, cancellationToken);
                else
                    complianceRepository.Update(compliance);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Verdict] overall recompute failed for stock {stockId} ({ex.Message}); keeping previous stored value.");
            }
        }
    }
}
