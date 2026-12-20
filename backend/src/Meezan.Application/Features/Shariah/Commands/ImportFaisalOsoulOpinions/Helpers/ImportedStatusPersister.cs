using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Shariah.Commands.ImportFaisalOsoulOpinions.Helpers;

public static class ImportedStatusPersister
{
    public static async Task PersistResolvedStatusesAsync(
        IShariahComplianceRepository complianceRepository,
        IStockShariahMetricsRepository metricsRepository,
        IShariahSourceOpinionRepository opinionRepository,
        IStockRepository stockRepository,
        Dictionary<string, Stock> byTicker,
        HashSet<int> affectedStockIds,
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        foreach (var stockId in affectedStockIds)
        {
            try
            {
                var compliance = await complianceRepository.GetByStockIdAsync(stockId, cancellationToken);
                if (compliance == null) continue;

                var metrics = await metricsRepository.GetByStockIdAsync(stockId, cancellationToken);
                var opinions = await opinionRepository.GetByStockIdAsync(stockId, cancellationToken);

                bool dirty = false;

                bool hasBoardNow = ShariahBoardDetector.IsBoardNote(compliance.Note)
                    || opinions.Any(o => ShariahBoardDetector.IsBoardNote(o.Note));
                if (compliance.HasShariahBoard != hasBoardNow)
                {
                    compliance.HasShariahBoard = hasBoardNow;
                    dirty = true;
                }

                if (compliance.HalalStatus == null && metrics != null)
                {
                    var halal = ShariahVerdictService.ComputeForStock(metrics, compliance);
                    if (ShariahVerdictService.TryApplyHalal(compliance, halal))
                        dirty = true;
                }

                bool member = await stockRepository.IsShariahIndexMemberAsync(stockId, cancellationToken);
                if (ShariahVerdictService.ApplyOverall(
                        compliance, metrics?.EffectiveCoreActivityCompliant, opinions, member))
                {
                    dirty = true;
                }

                if (dirty)
                {
                    compliance.UpdatedAt = now;
                    complianceRepository.Update(compliance);
                }
            }
            catch (Exception ex)
            {
                var ticker = byTicker.FirstOrDefault(kv => kv.Value.Id == stockId).Key ?? stockId.ToString();
                Console.WriteLine($"[Verdict] overall recompute failed for {ticker} ({ex.Message}); keeping previous stored value.");
            }
        }
    }
}
