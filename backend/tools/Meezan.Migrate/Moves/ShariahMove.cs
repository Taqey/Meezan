using Meezan.Application.Features.Shariah.Common.Helpers;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Migrate.Old;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Migrate.Moves;

/// <summary>Numbers set by hand. In the new schema the whole verdict is then manual, not one field of it.</summary>
internal sealed class ShariahMove(MeezanDbContext context, MoveReport report, DateTime now)
{
    public async Task RunAsync(OldDatabase old, CancellationToken cancellationToken)
    {
        foreach (var item in old.ShariahOverrides)
        {
            var ticker = item.Ticker.TrimEnd('.');
            if (await context.Stocks.Where(x => x.Ticker == ticker).Select(x => (int?)x.Id).SingleOrDefaultAsync(cancellationToken) is not { } stockId)
            {
                report.Leave($"Stock {ticker}: not in the new database, its Shariah numbers stay behind.");
                continue;
            }

            var verdict = await context.ShariahVerdicts.SingleOrDefaultAsync(x => x.StockId == stockId, cancellationToken);
            if (verdict is { IsManual: true }) continue;
            if (verdict is null) context.Add(verdict = VerdictMapping.New(stockId, now));
            verdict.IsManual = true;
            (verdict.ActivityOk, verdict.ActivityAr, verdict.ActivityEn) = (item.ActivityOk, item.ActivityAr, item.ActivityEn);
            (verdict.ProhibitedIncomePct, verdict.InterestDebtPct) = (item.ProhibitedIncomePct, item.InterestDebtPct);
            (verdict.MusaffaRatePct, verdict.SpRatePct, verdict.AaoifiIncomePerShare) = (item.MusaffaRatePct, item.SpRatePct, item.AaoifiIncomePerShare);
            VerdictRevision.Revise(verdict, await context.ShariahOpinions.Where(x => x.StockId == stockId).ToListAsync(cancellationToken), now);
            report.Count("manual Shariah verdicts");
        }
    }
}
