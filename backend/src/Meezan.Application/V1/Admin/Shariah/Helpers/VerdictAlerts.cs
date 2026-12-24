using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Domain.App;

namespace Meezan.Application.V1.Admin.Shariah.Helpers;

public static class VerdictAlerts
{
    /// <summary>Marks the alerts of everyone who asked to know when these verdicts change; their notices show it from then on.</summary>
    public static async Task StampAsync(IUnitOfWork work, IReadOnlyCollection<int> stockIds, DateTime now, CancellationToken cancellationToken)
    {
        if (stockIds.Count == 0) return;
        var alerts = await work.Alerts.GetActiveAsync(AlertRule.ShariahChanged, stockIds, cancellationToken);
        if (alerts.Count == 0) return;
        foreach (var alert in alerts) alert.Trigger(now);
        work.Enqueue(new CacheTagsChanged([.. alerts.Select(x => x.UserId).Distinct().Select(CacheTags.User)]));
    }
}
