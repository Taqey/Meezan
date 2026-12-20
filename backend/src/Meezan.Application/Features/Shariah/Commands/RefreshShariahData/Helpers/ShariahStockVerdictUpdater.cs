using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Features.Shariah.Commands.RefreshShariahData.Helpers;

public static class ShariahStockVerdictUpdater
{
    public static async Task<(int PctUpdated, int SkippedNoValue, int SkippedNotFound)> ApplyAsync(
        IShariahComplianceRepository complianceRepository,
        IStockRepository stockRepository,
        ShariahCompliance? compliance,
        int stockId,
        string symbol,
        decimal? spHaramEarningPercentage,
        decimal? newEffRevenue,
        decimal? newEffDebt,
        bool? newEffActivity,
        bool ratiosChanged,
        bool opinionsChanged,
        IReadOnlyCollection<ShariahSourceOpinion> opinions,
        DateTime now,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        if (compliance == null)
        {
            try
            {
                var v0 = ShariahVerdictService.Compute(newEffRevenue, newEffDebt, null, null, newEffActivity);
                compliance = new ShariahCompliance
                {
                    StockId = stockId,
                    Status = ShariahStatus.Pending,
                    Pct = spHaramEarningPercentage,
                    Note = null,
                    HasShariahBoard = false,
                    ViaScholarsOnly = false,
                    VerdictDetailsJson = null,
                    HalalStatus = null,
                    VerdictSource = null,
                    LastCheckedAt = now,
                    UpdatedAt = now
                };
                ShariahVerdictService.TryApplyHalal(compliance, v0, logger);
                bool member0 = await stockRepository.IsShariahIndexMemberAsync(stockId, cancellationToken);
                ShariahVerdictService.ApplyOverall(compliance, newEffActivity, opinions, member0, logger);
                await complianceRepository.AddAsync(compliance, cancellationToken);
                return (0, 0, 0);
            }
            catch (Exception vex)
            {
                logger.LogWarning(vex, "Verdict recompute failed for new stock {Symbol}; keeping no row.", symbol);
                return (0, 0, 1);
            }
        }

        int pctUpdated = 0;
        int skippedNoValue = 0;
        bool dirty = false;

        bool hasBoardNow = ShariahBoardDetector.IsBoardNote(compliance.Note)
            || opinions.Any(o => ShariahBoardDetector.IsBoardNote(o.Note));
        if (compliance.HasShariahBoard != hasBoardNow)
        {
            compliance.HasShariahBoard = hasBoardNow;
            dirty = true;
        }

        if (ratiosChanged)
        {
            try
            {
                var v = ShariahVerdictService.Compute(newEffRevenue, newEffDebt, null, null, newEffActivity);
                ShariahVerdictService.TryApplyHalal(compliance, v, logger);
                dirty = true;
            }
            catch (Exception vex)
            {
                logger.LogWarning(vex, "Halal verdict recompute failed for stock {Symbol}; keeping previous stored value.", symbol);
            }
        }

        if (ratiosChanged || opinionsChanged)
        {
            try
            {
                bool member = await stockRepository.IsShariahIndexMemberAsync(stockId, cancellationToken);
                if (ShariahVerdictService.ApplyOverall(compliance, newEffActivity, opinions, member, logger))
                    dirty = true;
            }
            catch (Exception vex)
            {
                logger.LogWarning(vex, "Overall verdict recompute failed for stock {Symbol}; keeping previous stored value.", symbol);
            }
        }

        if (compliance.Status == ShariahStatus.Compliant && compliance.Pct == null)
        {
            if (spHaramEarningPercentage.HasValue)
            {
                compliance.Pct = spHaramEarningPercentage.Value;
                dirty = true;
                pctUpdated++;
            }
            else
            {
                skippedNoValue++;
            }
        }

        if (dirty)
        {
            compliance.UpdatedAt = now;
            complianceRepository.Update(compliance);
        }

        return (pctUpdated, skippedNoValue, 0);
    }
}
